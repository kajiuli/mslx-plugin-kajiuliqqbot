<script setup lang="ts">
import { ref, onMounted, onUnmounted, computed } from 'vue';
import { MessagePlugin } from 'tdesign-vue-next';
import request from 'mslx-request';

const API = '/api/plugin/mslx-plugin-kajiuli-qqbot/qq';

type ServerEvents = {
  open: boolean; close: boolean; restart: boolean; offline: boolean;
  recover: boolean; join: boolean; quit: boolean; death: boolean; count: boolean;
};
type CustomCommand = { name: string; cmd: string };
type ServerCfg = {
  instanceId: number; name: string; groupOpenId: string; channelId: string;
  syncCode: string; chatBridge: boolean; allowCmd: boolean;
  offlineMinutes: number; restartWindow: number; events: ServerEvents;
};
type Config = {
  qq: {
    appId: string; appSecret: string; ownerOpenIds: string[]; intents: number;
    customCommands: CustomCommand[]; customOwnerOnly: boolean; showServerTag: boolean;
    auth: { apiRoot: string; registerUrl: string };
  };
  servers: ServerCfg[];
};

const loading = ref(true);
const loadError = ref('');
const saving = ref(false);
const savingSrv = ref('');
const busy = ref('');
const status = ref<any>({ qq: {}, stats: {}, servers: [] });
const cfg = ref<Config | null>(null);
const instances = ref<{ id: number; name: string; running: boolean }[]>([]);
const recent = ref<any[]>([]);
const logs = ref<any[]>([]);
const secretInput = ref('');
const ownerText = ref('');
const testText = ref('');
const lastSeq = ref(0);
const expanded = ref<number | null>(null);
let timer: any = null;

const BIT_GROUP = 1 << 25;
const BIT_GUILD_AT = 1 << 30;
const BIT_GUILD_DM = 1 << 12;

const online = computed(() => status.value?.qq?.status === 'online');
const statusText = computed(() => {
  const s = status.value?.qq?.status;
  if (s === 'online') return status.value?.qq?.selfName ? `已上线：${status.value.qq.selfName}` : '已上线';
  if (s === 'connecting') return '正在连接…';
  if (s === 'error') return '连接失败';
  return '未连接';
});

function newEvents(): ServerEvents {
  return { open: true, close: true, restart: false, offline: false, recover: false, join: false, quit: false, death: false, count: false };
}

// 面板里的请求必须走宿主注入的 mslx-request，才会自动带上登录 Token
function hostRequest(): any {
  const w = window as any;
  const r = w.mslxRequest || w.MSLX_API || w.mslxApi || (request as any);
  return r && typeof r.get === 'function' ? r : null;
}

const routeInfo = ref('');

function unwrap(res: any) {
  if (!res || typeof res !== 'object') return res;
  // 兼容 axios 原始响应 {status, data, config}
  if (res.data !== undefined && (res.status !== undefined || res.config !== undefined)) res = res.data;
  if (res && typeof res === 'object' && res.code !== undefined) {
    if (res.code !== 200) throw new Error(res.message || '请求失败');
    return res.data;
  }
  return res;
}

async function api(path: string, opts: any = {}) {
  const method = (opts.method || 'GET').toUpperCase();
  const payload = opts.body ? JSON.parse(opts.body) : undefined;
  const hr = hostRequest();
  routeInfo.value = hr ? '宿主 mslxRequest' : '浏览器 fetch（未拿到宿主请求实例）';
  let raw: any;
  if (hr) {
    // 强制走本机节点，并使用面板登录的 token（宿主拦截器会自动补 x-user-token）
    const opt = { requestToSlaveNode: false, withToken: true };
    raw = method === 'GET'
      ? await hr.get({ url: API + path }, opt)
      : await hr.post({ url: API + path, data: payload }, opt);
  } else {
    const token = localStorage.getItem('mslx-web-token') || '';
    const res = await fetch(API + path, {
      method,
      credentials: 'include',
      headers: {
        'Content-Type': 'application/json',
        ...(token ? { 'x-user-token': token } : {}),
      },
      body: payload ? JSON.stringify(payload) : undefined,
    });
    if (!res.ok) throw new Error(`请求失败 HTTP ${res.status}${res.status === 401 ? '（认证凭证没带上）' : ''}`);
    raw = await res.json();
  }
  return unwrap(raw);
}

async function loadAll() {
  loadError.value = '';
  loading.value = true;
  try {
    const [st, cf, inst] = await Promise.all([api('/status'), api('/config'), api('/instances')]);
    status.value = st;
    cfg.value = cf.config;
    instances.value = inst;
    ownerText.value = (cf.config.qq.ownerOpenIds || []).join('\n');
    if (!cfg.value!.servers) cfg.value!.servers = [];
    await Promise.all([loadRecent(), loadLogs()]);
  } catch (e: any) {
    loadError.value = e?.message || String(e);
    MessagePlugin.error(loadError.value);
  } finally {
    loading.value = false;
  }
}

async function refreshStatus() {
  try { status.value = await api('/status'); } catch { }
}

async function loadRecent() {
  try { recent.value = await api('/recent'); } catch { }
}

async function loadLogs() {
  try {
    const list = await api('/logs?count=200&after=' + lastSeq.value);
    if (list && list.length) {
      logs.value = logs.value.concat(list).slice(-200);
      lastSeq.value = list[list.length - 1].seq;
    }
  } catch { }
}

function hasBit(bit: number) { return ((cfg.value?.qq.intents || 0) & bit) !== 0; }
function toggleBit(bit: number) {
  if (!cfg.value) return;
  cfg.value.qq.intents = hasBit(bit) ? (cfg.value.qq.intents & ~bit) : (cfg.value.qq.intents | bit);
}

async function save() {
  if (!cfg.value) return;
  saving.value = true;
  try {
    cfg.value.qq.ownerOpenIds = ownerText.value
      .split(/[\s,，;；]+/)
      .map((s) => s.trim())
      .filter((s) => s.length > 0);
    await api('/config', {
      method: 'POST',
      body: JSON.stringify({
        config: cfg.value,
        appSecret: secretInput.value || undefined,
        restartGateway: true,
      }),
    });
    secretInput.value = '';
    MessagePlugin.success('已保存，正在按新配置连接');
    setTimeout(refreshStatus, 1500);
  } catch (e: any) {
    MessagePlugin.error(e.message);
  } finally {
    saving.value = false;
  }
}

async function saveServer(s: ServerCfg) {
  if (!s.instanceId) {
    MessagePlugin.warning('先在上面选一个实例');
    return;
  }
  const key = `${s.instanceId}`;
  if (savingSrv.value === key) return;
  savingSrv.value = key;
  try {
    await api('/config/server', {
      method: 'POST',
      body: JSON.stringify({ server: JSON.parse(JSON.stringify(s)) }),
    });
    MessagePlugin.success(`「${s.name || '#' + s.instanceId}」已保存`);
    setTimeout(refreshStatus, 600);
  } catch (e: any) {
    MessagePlugin.error('保存失败：' + e.message);
  } finally {
    savingSrv.value = '';
  }
}

async function reloadFromPanel() {  busy.value = 'reload';
  try {
    const data = await api('/config/reload', { method: 'POST' });
    cfg.value = data.config;
    ownerText.value = (data.config.qq.ownerOpenIds || []).join('\n');
    secretInput.value = '';
    MessagePlugin.success(data.source === 'panel' ? '已读取 MSLX 插件配置并重连' : '面板里还没有配置，读的是数据目录里的副本');
    setTimeout(refreshStatus, 1200);
  } catch (e: any) {
    MessagePlugin.error(e.message);
  } finally {
    busy.value = '';
  }
}

async function reconnect() {  busy.value = 'reconnect';
  try {
    await api('/gateway/restart', { method: 'POST' });
    MessagePlugin.success('已发起重连，看下面的日志');
    setTimeout(refreshStatus, 1500);
  } catch (e: any) {
    MessagePlugin.error(e.message);
  } finally {
    busy.value = '';
  }
}

async function stopBot() {
  busy.value = 'stop';
  try {
    await api('/gateway/stop', { method: 'POST' });
    MessagePlugin.success('已断开');
    setTimeout(refreshStatus, 500);
  } catch (e: any) {
    MessagePlugin.error(e.message);
  } finally {
    busy.value = '';
  }
}

async function sendTest(target?: ServerCfg) {
  busy.value = 'test';
  try {
    const data = await api('/test', {
      method: 'POST',
      body: JSON.stringify({
        groupOpenId: target?.groupOpenId || '',
        channelId: target?.channelId || '',
        text: testText.value || undefined,
      }),
    });
    MessagePlugin.success(`已发送，去${data.group ? ' 群' : ''}${data.channel ? ' 频道' : ''}里看看`);
  } catch (e: any) {
    MessagePlugin.error(e.message);
  } finally {
    busy.value = '';
  }
}

function addServer() {
  if (!cfg.value) return;
  const used = new Set(cfg.value.servers.map((s) => s.instanceId));
  const free = instances.value.find((i) => !used.has(i.id)) || instances.value[0];
  cfg.value.servers.push({
    instanceId: free ? free.id : 1,
    name: free ? free.name : '',
    groupOpenId: '',
    channelId: '',
    syncCode: '',
    chatBridge: true,
    allowCmd: true,
    offlineMinutes: 10,
    restartWindow: 300,
    events: newEvents(),
  });
}

function removeServer(i: number) {
  cfg.value?.servers.splice(i, 1);
}

function addCustom() {
  cfg.value?.qq.customCommands.push({ name: '', cmd: '' });
}

function applyRecent(kind: 'group' | 'guild', s: ServerCfg) {
  const first = recent.value.find((r) => r.kind === kind);
  if (!first) {
    MessagePlugin.warning(kind === 'group' ? '还没收到过群消息，先把机器人拉进群并 @ 它一下' : '还没收到过频道消息');
    return;
  }
  if (kind === 'group') s.groupOpenId = first.id;
  else s.channelId = first.id;
  MessagePlugin.success('填好了');
}

function copy(text: string) {
  navigator.clipboard?.writeText(text).then(
    () => MessagePlugin.success('已复制'),
    () => MessagePlugin.warning('复制失败，手动选中吧')
  );
}

function fmtTime(ms: number) {
  if (!ms) return '-';
  const d = new Date(ms);
  const p = (n: number) => String(n).padStart(2, '0');
  return `${p(d.getMonth() + 1)}-${p(d.getDate())} ${p(d.getHours())}:${p(d.getMinutes())}:${p(d.getSeconds())}`;
}

function kindName(kind: string) {
  return kind === 'group' ? '群聊' : kind === 'c2c' ? '单聊' : '频道';
}

// 本页是浅色 PPT 主题，声明 light 让浏览器别做「强制深色」自动反色
let metaEl: HTMLMetaElement | null = null;
let styleEl: HTMLStyleElement | null = null;
let oldScheme = '';

onMounted(async () => {
  oldScheme = document.documentElement.style.colorScheme;
  document.documentElement.style.colorScheme = 'light';
  metaEl = document.createElement('meta');
  metaEl.name = 'color-scheme';
  metaEl.content = 'light';
  document.head.appendChild(metaEl);

  // 把浅色底铺到外层容器上，防止宿主暗色主题从页面外层透出来
  styleEl = document.createElement('style');
  styleEl.id = 'qq-theme-lock';
  styleEl.textContent =
    'html,body{background:#F7FBFF !important;color:#14304D !important;}' +
    'body>#app,body>#root,.mslx-layout,.mslx-container,.el-main,.el-container{' +
    'background:#F7FBFF !important;color:#14304D !important;}';
  document.head.appendChild(styleEl);

  await loadAll();
  timer = setInterval(async () => {
    await refreshStatus();
    await loadLogs();
    // 最近目标（群/频道）也一起刷新，这样不用重开页面就能点「用最近一个」
    await loadRecent();
  }, 4000);
});

onUnmounted(() => {
  if (timer) clearInterval(timer);
  metaEl?.remove();
  metaEl = null;
  styleEl?.remove();
  styleEl = null;
  document.documentElement.style.colorScheme = oldScheme;
});
</script>

<template>
  <div class="qq-theme">
    <!-- 顶部状态 -->
    <section class="card hero">
      <div class="hero-top">
        <span class="dot" :class="online ? 'dot-ok' : statusText === '连接失败' ? 'dot-err' : 'dot-idle'"></span>
        <h1 class="hero-title">QQ 官方机器人</h1>
        <span class="chip" :class="online ? 'chip-ok' : 'chip-mute'">{{ statusText }}</span>
        <span v-if="status.qq?.appId" class="hero-meta">AppID {{ status.qq.appId }}</span>
        <div class="hero-actions">
          <button class="btn-ghost" :disabled="busy === 'reconnect'" @click="reconnect">重连</button>
          <button class="btn-ghost" :disabled="busy === 'stop'" @click="stopBot">断开</button>
        </div>
      </div>

      <p v-if="status.qq?.error" class="err-text">{{ status.qq.error }}</p>

      <div class="stat-grid">
        <div class="stat"><div class="stat-num">{{ status.stats?.msgsIn ?? 0 }}</div><div class="stat-label">收到消息</div></div>
        <div class="stat"><div class="stat-num">{{ status.stats?.msgsOut ?? 0 }}</div><div class="stat-label">发出消息</div></div>
        <div class="stat"><div class="stat-num">{{ status.stats?.cmds ?? 0 }}</div><div class="stat-label">执行命令</div></div>
        <div class="stat"><div class="stat-num">{{ status.servers?.length ?? 0 }}</div><div class="stat-label">接入实例</div></div>
        <div class="stat"><div class="stat-num">{{ status.stats?.bindings ?? 0 }}</div><div class="stat-label">已绑定玩家</div></div>
      </div>
    </section>

    <!-- 连接配置 -->
    <section v-if="!cfg" class="card">
      <div class="empty">
        <template v-if="!loadError">正在读取插件配置…</template>
        <template v-else>
          <b>读取失败：</b>{{ loadError }}
        </template>
      </div>
      <p v-if="loadError" class="hint">请求方式：{{ routeInfo }}　接口：{{ API }}/config</p>
      <div v-if="loadError" class="actions-row">
        <button class="btn-primary" @click="loadAll">重试</button>
      </div>
    </section>

    <template v-if="cfg">
    <section class="card">
      <div class="card-head"><i class="bar"></i><h2>连接</h2></div>
      <p class="hint">
        去 <a href="https://q.qq.com" target="_blank" class="link">q.qq.com</a> 建一个机器人，把「开发设置」里的 AppID 和 AppSecret 填进来。
        插件走 WebSocket 长连接，不用公网 IP、也不用配回调地址；机器人上线后把它拉进群，@ 它发「帮助」就能用。
      </p>
      <p class="hint">
        这里改的就是 <b>MSLX 插件管理里那份插件配置</b>：在插件管理点「配置」直接改 JSON 也行，改完回来点「从面板重新读取」。
        当前来源：{{ status.configSource === 'panel' ? 'MSLX 插件配置' : '数据目录副本' }}。
      </p>

      <div class="grid-2">
        <label class="field">
          <span>AppID</span>
          <input v-model="cfg!.qq.appId" class="input" placeholder="1020xxxxxx" />
        </label>
        <label class="field">
          <span>AppSecret</span>
          <input v-model="secretInput" class="input"
                 :placeholder="cfg?.qq?.appSecret ? `已配置 ${(cfg.qq as any).appSecret}` : '填机器人的 AppSecret'" />
        </label>
      </div>

      <label class="field mt-4">
        <span>服主 openid（一行一个，留空则谁都能用管理命令）</span>
        <textarea v-model="ownerText" class="input mono h-24"
                  placeholder="先在群里 @ 机器人 发「我是谁」拿到自己的 openid，复制过来"></textarea>
      </label>

      <div class="mt-4">
        <div class="field-label">订阅事件</div>
        <div class="check-list">
          <label class="check"><input type="checkbox" :checked="hasBit(BIT_GROUP)" @change="toggleBit(BIT_GROUP)" /> 群聊 @我 与私聊（必选）</label>
          <label class="check"><input type="checkbox" :checked="hasBit(BIT_GUILD_AT)" @change="toggleBit(BIT_GUILD_AT)" /> 频道里 @我（想在 QQ 频道用就勾上）</label>
          <label class="check"><input type="checkbox" :checked="hasBit(BIT_GUILD_DM)" @change="toggleBit(BIT_GUILD_DM)" /> 频道私信（没开这个权限先别勾，否则会连不上）</label>
        </div>
      </div>

      <div class="actions-row">
        <button class="btn-primary" :disabled="saving" @click="save">{{ saving ? '保存中…' : '保存并连接' }}</button>
        <button class="btn-ghost" :disabled="busy === 'reload'" @click="reloadFromPanel">从面板重新读取</button>
        <button class="btn-ghost" :disabled="busy === 'test'" @click="sendTest()">发条测试消息</button>
        <input v-model="testText" class="input grow" placeholder="测试内容（留空发默认文案）" />
      </div>
    </section>

    <!-- 服务器 -->
    <section class="card">
      <div class="card-head">
        <i class="bar"></i><h2>服务器</h2>
        <button class="btn-ghost ml-auto" @click="addServer">添加实例</button>
      </div>
      <p class="hint">
        一个群/频道只接一台服。不知道群 openid 的话，把机器人拉进群 @ 它一下，下面「最近会话」里就会出现；
        也可以在群里直接发「绑定群 &lt;服名&gt;」。
      </p>

      <div v-if="!cfg!.servers.length" class="empty">还没有接入实例，点右上角「添加实例」</div>

      <div v-for="(s, i) in cfg!.servers" :key="i" class="srv">
        <div class="srv-head">
          <select v-model.number="s.instanceId" class="input w-48">
            <option v-for="ins in instances" :key="ins.id" :value="ins.id">{{ ins.name }}（#{{ ins.id }}）</option>
          </select>
          <input v-model="s.name" class="input w-42" placeholder="QQ 里显示的名字" />
          <span class="chip" :class="status.servers?.find((x: any) => x.instanceId === s.instanceId)?.running ? 'chip-ok' : 'chip-mute'">
            {{ status.servers?.find((x: any) => x.instanceId === s.instanceId)?.running ? '运行中' : '未运行' }}
          </span>
          <button class="link-btn danger ml-auto" @click="removeServer(i)">移除</button>
          <button class="mini mini-save" :disabled="savingSrv === `${s.instanceId}`" @click="saveServer(s)">
            {{ savingSrv === `${s.instanceId}` ? '保存中…' : '保存这台' }}
          </button>
        </div>

        <div class="grid-2 mt-3">
          <label class="field">
            <span class="field-inline">群 openid
              <button class="mini" @click="applyRecent('group', s)">用最近一个</button>
            </span>
            <input v-model="s.groupOpenId" class="input mono" placeholder="群里 @ 机器人 一次就会出现在下面" />
          </label>
          <label class="field">
            <span class="field-inline">频道 ID
              <button class="mini" @click="applyRecent('guild', s)">用最近一个</button>
            </span>
            <input v-model="s.channelId" class="input mono" placeholder="QQ 频道的频道 ID，可留空" />
          </label>
          <label class="field">
            <span>同步码（玩家在群里发「同步码」能看到）</span>
            <input v-model="s.syncCode" class="input mono" placeholder="比如 x7k2-9f1" />
          </label>
          <div class="check-list center">
            <label class="check"><input v-model="s.chatBridge" type="checkbox" /> 聊天互通（游戏 ↔ 群/频道）</label>
            <label class="check"><input v-model="s.allowCmd" type="checkbox" /> 允许在 QQ 里执行命令</label>
          </div>
        </div>

        <div class="actions-row">
          <button class="mini" @click="expanded = expanded === i ? null : i">
            {{ expanded === i ? '收起播报设置' : '播报设置' }}
          </button>
          <button class="mini" @click="sendTest(s)">往这里发测试</button>
        </div>

        <div v-if="expanded === i" class="srv-sub">
          <div class="field-label">播报哪些事件</div>
          <div class="check-grid">
            <label class="check"><input v-model="s.events.open" type="checkbox" /> 开服</label>
            <label class="check"><input v-model="s.events.close" type="checkbox" /> 停服</label>
            <label class="check"><input v-model="s.events.restart" type="checkbox" /> 重启</label>
            <label class="check"><input v-model="s.events.offline" type="checkbox" /> 离线告警</label>
            <label class="check"><input v-model="s.events.recover" type="checkbox" /> 崩溃自动恢复</label>
            <label class="check"><input v-model="s.events.join" type="checkbox" /> 玩家进入</label>
            <label class="check"><input v-model="s.events.quit" type="checkbox" /> 玩家离开</label>
            <label class="check"><input v-model="s.events.death" type="checkbox" /> 死亡信息</label>
            <label class="check"><input v-model="s.events.count" type="checkbox" /> 人数变化</label>
          </div>
          <div class="grid-2 mt-3">
            <label class="field">
              <span>离线多少分钟后告警</span>
              <input v-model.number="s.offlineMinutes" type="number" min="1" class="input" />
            </label>
            <label class="field">
              <span>多少秒内重连算「重启」</span>
              <input v-model.number="s.restartWindow" type="number" min="30" class="input" />
            </label>
          </div>
          <p class="note">群主动消息每月只有 4 条，长期播报建议填一个频道 ID；频道额度稳定得多。</p>
        </div>
      </div>
    </section>

    <!-- 自定义命令 -->
    <section class="card">
      <div class="card-head">
        <i class="bar"></i><h2>自定义命令</h2>
        <button class="btn-ghost ml-auto" @click="addCustom">加一条</button>
      </div>
      <p class="hint">左边是群里发的词，右边是实际下发的原版命令（不带 /）。</p>
      <div v-for="(c, i) in cfg!.qq.customCommands" :key="i" class="row">
        <input v-model="c.name" class="input w-40" placeholder="白天" />
        <span class="arrow">→</span>
        <input v-model="c.cmd" class="input grow mono" placeholder="time set day" />
        <button class="mini" @click="cfg!.qq.customCommands.splice(i, 1)">删除</button>
      </div>
      <label class="check mt-3"><input v-model="cfg!.qq.customOwnerOnly" type="checkbox" /> 只有服主能用自定义命令</label>
    </section>

    <!-- 最近会话 -->
    <section class="card">
      <div class="card-head">
        <i class="bar"></i><h2>最近会话</h2>
        <button class="btn-ghost ml-auto" @click="loadRecent">刷新</button>
      </div>
      <p class="hint">机器人收到过消息的群、单聊、频道。填配置时直接复制这里的 ID。</p>
      <div v-if="!recent.length" class="empty">还没收到消息。把机器人拉进群，@ 它发一句「帮助」。</div>
      <div v-for="r in recent" :key="r.kind + r.id" class="recent-row">
        <span class="chip chip-soft">{{ kindName(r.kind) }}</span>
        <span class="recent-name">{{ r.name || '未命名' }}</span>
        <code class="recent-id">{{ r.id }}</code>
        <span class="recent-time">{{ fmtTime(r.at) }} · {{ r.hits }} 次</span>
        <button class="mini" @click="copy(r.id)">复制</button>
      </div>
    </section>

    <!-- 日志 -->
    <section class="card">
      <div class="card-head">
        <i class="bar"></i><h2>运行日志</h2>
        <button class="btn-ghost ml-auto" @click="logs = []; lastSeq = 0">清屏</button>
      </div>
      <div class="log-box">
        <div v-if="!logs.length" class="log-empty">暂无日志</div>
        <div v-for="l in logs" :key="l.seq" class="log-line" :class="'lv-' + l.level">
          <span class="log-time">{{ l.clock }}</span>
          <span class="log-msg">{{ l.message }}</span>
        </div>
      </div>
    </section>
    </template>

    <div class="foot">数据保存在 {{ status.dataPath || '插件数据目录' }}</div>
  </div>
</template>

<style scoped>
@unocss;

.qq-theme {
  --qq-bg: #F7FBFF;
  --qq-card: #FFFFFF;
  --qq-primary: #2A6FD6;
  --qq-primary-dark: #1F5CB8;
  --qq-ink: #14304D;
  --qq-sub: #5F7C99;
  --qq-border: #C9DFF5;
  --qq-border-strong: #A9BFD4;
  --qq-soft: #F2F8FF;
  --qq-chip: #C6E4FF;
  --qq-chip-soft: #E3F1FF;
  --qq-accent: #FFEFB0;
  --qq-ok: #2BA471;
  --qq-err: #C0504D;

  position: relative;
  display: flex;
  flex-direction: column;
  gap: 16px;
  padding: 20px 20px 40px;
  border-radius: 20px;
  background:
    radial-gradient(640px 320px at 100% 0%, #E3F1FF 0%, rgba(227, 241, 255, 0) 70%),
    radial-gradient(520px 260px at 0% 100%, #F2F8FF 0%, rgba(242, 248, 255, 0) 70%),
    var(--qq-bg);
  color: var(--qq-ink);
  font-family: 'Microsoft YaHei', '微软雅黑', 'PingFang SC', system-ui, sans-serif;
  overflow: hidden;
}

.qq-theme::before {
  content: '';
  position: absolute;
  inset: 0 0 auto 0;
  height: 4px;
  background: var(--qq-primary);
}

.card {
  position: relative;
  background: var(--qq-card);
  border: 1px solid var(--qq-border);
  border-radius: 16px;
  padding: 20px;
  box-shadow: 0 1px 2px rgba(20, 48, 77, 0.04);
}

.hero { border-color: var(--qq-chip); overflow: hidden; }

/* —— PPT 同款装饰圆：卡片角落的半透明大圆 —— */
.hero::after,
.card::after {
  content: '';
  position: absolute;
  right: -56px;
  bottom: -70px;
  width: 180px;
  height: 180px;
  border-radius: 50%;
  background: radial-gradient(circle at 50% 50%, rgba(42, 111, 214, 0.12) 0%, rgba(42, 111, 214, 0.06) 62%, rgba(42, 111, 214, 0) 72%);
  pointer-events: none;
}

/* hero 里再来两圈，一大一小，像 PPT 封面那样叠着 */
.hero::before {
  content: '';
  position: absolute;
  left: -90px;
  top: -120px;
  width: 320px;
  height: 320px;
  border-radius: 50%;
  background: radial-gradient(circle at 50% 50%, rgba(198, 228, 255, 0.55) 0%, rgba(198, 228, 255, 0.22) 58%, rgba(198, 228, 255, 0) 70%);
  pointer-events: none;
}

/* 统计小卡也带一个更小的圆，跟同步页那种效果一致 */
.stat { position: relative; overflow: hidden; }
.stat::after {
  content: '';
  position: absolute;
  right: -26px;
  bottom: -34px;
  width: 86px;
  height: 86px;
  border-radius: 50%;
  background: radial-gradient(circle at 50% 50%, rgba(42, 111, 214, 0.10) 0%, rgba(42, 111, 214, 0) 70%);
  pointer-events: none;
}

.hero-top { display: flex; flex-wrap: wrap; align-items: center; gap: 10px; }
.hero-title { font-size: 19px; font-weight: 800; letter-spacing: .5px; margin: 0; }
.hero-meta { font-size: 12px; color: var(--qq-sub); }
.hero-actions { display: flex; gap: 8px; margin-left: auto; }

.dot { width: 9px; height: 9px; border-radius: 50%; }
.dot-ok { background: var(--qq-ok); box-shadow: 0 0 0 3px rgba(43, 164, 113, .16); }
.dot-err { background: var(--qq-err); box-shadow: 0 0 0 3px rgba(192, 80, 77, .16); }
.dot-idle { background: var(--qq-border-strong); }

.err-text {
  margin: 10px 0 0;
  font-size: 12px;
  color: var(--qq-err);
  word-break: break-all;
  background: rgba(192, 80, 77, .06);
  border-left: 3px solid var(--qq-err);
  border-radius: 6px;
  padding: 8px 10px;
}

.stat-grid {
  display: grid;
  grid-template-columns: repeat(5, minmax(0, 1fr));
  gap: 10px;
  margin-top: 16px;
}
@media (max-width: 860px) { .stat-grid { grid-template-columns: repeat(2, minmax(0, 1fr)); } }
.stat { background: var(--qq-soft); border-radius: 12px; padding: 12px 14px; border: 1px solid #E3F1FF; }
.stat-num { font-size: 21px; font-weight: 800; color: var(--qq-primary); line-height: 1.2; }
.stat-label { font-size: 11px; color: var(--qq-sub); margin-top: 3px; }

.card-head { display: flex; align-items: center; gap: 10px; margin-bottom: 6px; }
.card-head h2 { font-size: 16px; font-weight: 800; margin: 0; }
.bar { width: 4px; height: 18px; border-radius: 4px; background: var(--qq-primary); display: inline-block; }

.hint { font-size: 12px; line-height: 1.8; color: var(--qq-sub); margin: 4px 0 0; }
.note {
  font-size: 12px; line-height: 1.7; color: #7A5B00;
  background: var(--qq-accent); border-radius: 8px; padding: 8px 10px; margin: 12px 0 0;
}
.link { color: var(--qq-primary); text-decoration: none; font-weight: 600; }
.link:hover { text-decoration: underline; }

.field { display: flex; flex-direction: column; gap: 6px; font-size: 13px; }
.field > span { color: var(--qq-sub); }
.field-inline { display: flex; align-items: center; gap: 8px; }
.field-label { font-size: 13px; font-weight: 700; color: var(--qq-ink); margin: 4px 0 8px; }

.grid-2 { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 14px; margin-top: 12px; }
@media (max-width: 780px) { .grid-2 { grid-template-columns: 1fr; } }

.input {
  width: 100%;
  border: 1px solid var(--qq-border);
  background: #fff;
  color: var(--qq-ink);
  border-radius: 10px;
  padding: 9px 11px;
  font-size: 13px;
  outline: none;
  font-family: inherit;
  transition: border-color .15s, box-shadow .15s;
}
.input::placeholder { color: #A9BFD4; }
.input:focus { border-color: var(--qq-primary); box-shadow: 0 0 0 3px rgba(42, 111, 214, .12); }
.mono { font-family: ui-monospace, Consolas, monospace; font-size: 12px; }
.grow { flex: 1; min-width: 160px; }
.w-40 { width: 160px; }
.w-42 { width: 170px; }
.w-48 { width: 200px; }
.h-24 { height: 96px; resize: vertical; }

.check-list { display: flex; flex-direction: column; gap: 8px; }
.check-list.center { justify-content: center; }
.check-grid { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 8px; }
@media (max-width: 780px) { .check-grid { grid-template-columns: repeat(2, minmax(0, 1fr)); } }
.check { display: inline-flex; align-items: center; gap: 8px; font-size: 13px; color: var(--qq-ink); cursor: pointer; }
.check input { accent-color: var(--qq-primary); width: 14px; height: 14px; }

.actions-row { display: flex; flex-wrap: wrap; align-items: center; gap: 10px; margin-top: 16px; }

.btn-primary {
  border: none;
  border-radius: 10px;
  padding: 9px 18px;
  font-size: 13px;
  font-weight: 700;
  font-family: inherit;
  color: #fff;
  background: linear-gradient(180deg, #3A7EE4 0%, var(--qq-primary) 100%);
  box-shadow: 0 2px 6px rgba(42, 111, 214, .25);
  cursor: pointer;
}
.btn-primary:hover { background: linear-gradient(180deg, #2A6FD6 0%, var(--qq-primary-dark) 100%); }
.btn-primary:disabled { opacity: .55; cursor: default; box-shadow: none; }

.btn-ghost {
  border: 1px solid var(--qq-border-strong);
  background: #fff;
  color: var(--qq-ink);
  border-radius: 10px;
  padding: 8px 14px;
  font-size: 13px;
  font-family: inherit;
  cursor: pointer;
  transition: all .15s;
}
.btn-ghost:hover { border-color: var(--qq-primary); color: var(--qq-primary); background: var(--qq-soft); }
.btn-ghost:disabled { opacity: .5; cursor: default; }

.chip {
  display: inline-flex;
  align-items: center;
  font-size: 11px;
  padding: 3px 9px;
  border-radius: 999px;
  background: var(--qq-chip-soft);
  color: var(--qq-ink);
  border: 1px solid #C9DFF5;
  white-space: nowrap;
}
.chip-ok { background: #E6F6EE; color: #1F7A52; border-color: #BFE6D3; }
.chip-soft { background: var(--qq-chip-soft); }
.chip-mute { background: #F2F5F9; color: var(--qq-sub); border-color: #E0E8F2; }

.mini {
  border: 1px dashed var(--qq-border-strong);
  background: transparent;
  color: var(--qq-sub);
  border-radius: 7px;
  padding: 3px 9px;
  font-size: 11px;
  font-family: inherit;
  cursor: pointer;
  white-space: nowrap;
}
.mini:hover { color: var(--qq-primary); border-color: var(--qq-primary); background: var(--qq-soft); }

.mini-save {
  border: 1px solid var(--qq-primary);
  background: var(--qq-primary);
  color: #fff;
  padding: 4px 12px;
  font-size: 12px;
}
.mini-save:hover { background: var(--qq-primary-dark, #1F5CB8); border-color: var(--qq-primary-dark, #1F5CB8); color: #fff; }
.mini-save:disabled { opacity: .6; cursor: default; }

.link-btn { border: none; background: none; font-size: 12px; color: var(--qq-primary); cursor: pointer; font-family: inherit; }
.link-btn.danger { color: var(--qq-err); }
.link-btn:hover { text-decoration: underline; }

.srv {
  border: 1px solid var(--qq-border);
  border-radius: 14px;
  padding: 16px;
  margin-top: 12px;
  background: linear-gradient(180deg, #FFFFFF 0%, #F8FBFF 100%);
}
.srv-head { display: flex; flex-wrap: wrap; align-items: center; gap: 10px; }
.srv-sub { margin-top: 14px; padding-top: 14px; border-top: 1px dashed var(--qq-border); }

.row { display: flex; flex-wrap: wrap; align-items: center; gap: 8px; margin-top: 10px; }
.arrow { color: var(--qq-sub); }

.empty {
  font-size: 12px;
  color: var(--qq-sub);
  padding: 18px;
  border: 1px dashed var(--qq-border);
  border-radius: 12px;
  margin-top: 12px;
  text-align: center;
}

.recent-row {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 10px;
  padding: 10px 2px;
  border-bottom: 1px dashed #E3F1FF;
}
.recent-row:last-child { border-bottom: none; }
.recent-name { font-size: 12px; color: var(--qq-sub); }
.recent-id { font-size: 12px; font-family: ui-monospace, Consolas, monospace; color: var(--qq-ink); word-break: break-all; }
.recent-time { font-size: 11px; color: #A9BFD4; margin-left: auto; }

.log-box {
  margin-top: 12px;
  max-height: 300px;
  overflow: auto;
  background: var(--qq-ink);
  border-radius: 12px;
  padding: 14px 16px;
}
.log-empty { font-size: 12px; color: #7E97B0; }
.log-line { display: flex; gap: 10px; font-family: ui-monospace, Consolas, monospace; font-size: 12px; line-height: 1.8; color: #E3F1FF; }
.log-time { color: #7E97B0; flex-shrink: 0; }
.log-msg { word-break: break-all; }
.lv-warn .log-msg { color: var(--qq-accent); }
.lv-error .log-msg { color: #FFB3B1; }
.lv-debug .log-msg { color: #A9BFD4; }

.foot { text-align: center; font-size: 11px; color: #A9BFD4; }

/* ---- 配色兜底：宿主暗色主题或浏览器强制反色不能把这套浅蓝主题吃掉 ---- */
.qq-theme {
  color-scheme: light !important;
  background-color: #F7FBFF !important;
  color: #14304D !important;
}
.qq-theme .card { background-color: #FFFFFF !important; border-color: #C9DFF5 !important; }
.qq-theme .hero { border-color: #C6E4FF !important; }
.qq-theme .hero-title,
.qq-theme .card-head h2,
.qq-theme .field-label,
.qq-theme .check,
.qq-theme .recent-id { color: #14304D !important; }
.qq-theme .hero-meta,
.qq-theme .stat-label,
.qq-theme .hint,
.qq-theme .recent-name,
.qq-theme .empty,
.qq-theme .field > span { color: #5F7C99 !important; }
.qq-theme .stat { background-color: #F2F8FF !important; border-color: #E3F1FF !important; }
.qq-theme .stat-num { color: #2A6FD6 !important; }
.qq-theme .input,
.qq-theme .btn-ghost { background-color: #FFFFFF !important; color: #14304D !important; }
.qq-theme .chip { background-color: #E3F1FF !important; color: #14304D !important; border-color: #C9DFF5 !important; }
.qq-theme .chip-ok { background-color: #E6F6EE !important; color: #1F7A52 !important; }
.qq-theme .chip-mute { background-color: #F2F5F9 !important; color: #5F7C99 !important; }
.qq-theme .note { background-color: #FFEFB0 !important; color: #7A5B00 !important; }
.qq-theme .srv { background: #FFFFFF !important; border-color: #C9DFF5 !important; }
.qq-theme .log-box { background-color: #14304D !important; }
.qq-theme .log-line { color: #E3F1FF !important; }
.qq-theme .btn-primary { color: #FFFFFF !important; background-color: #2A6FD6 !important; }
</style>
