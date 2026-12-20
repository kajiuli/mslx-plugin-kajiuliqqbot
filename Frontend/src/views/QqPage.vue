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
  broadcast: { enabled: boolean; minutes: number; text: string };
  alert: { enabled: boolean; keywords: string[]; cooldownMinutes: number };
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
const savingSrv = ref(0);
const busy = ref('');
const tab = ref<'servers' | 'bot' | 'bindings' | 'guide'>('servers');
const pane = ref<'overview' | 'admin' | 'wire' | 'events' | 'push'>('overview');
const status = ref<any>({ qq: {}, stats: {}, servers: [] });
const cfg = ref<Config | null>(null);
const instances = ref<{ id: number; name: string; running: boolean }[]>([]);
const recent = ref<any[]>([]);
const logs = ref<any[]>([]);
const bindings = ref<any[]>([]);
const avatars = ref<Record<string, string>>({});
const secretInput = ref('');
const ownerText = ref('');
const testText = ref('');
const lastSeq = ref(0);
const current = ref(0);
const actionLog = ref<{ t: string; text: string }[]>([]);
const alertTexts = ref<Record<number, string>>({});

const who = ref('');
const reason = ref('');
const item = ref('minecraft:diamond');
const itemCount = ref('1');
const target = ref('');
const mode = ref('survival');
const sayText = ref('');
const timeVal = ref('day');
const weatherVal = ref('clear');

let timer: any = null;

const online = computed(() => status.value?.qq?.status === 'online');
const statusText = computed(() => {
  const s = status.value?.qq?.status;
  if (s === 'online') return status.value?.qq?.selfName ? `已上线：${status.value.qq.selfName}` : '已上线';
  if (s === 'connecting') return '正在连接…';
  if (s === 'error') return '连接失败';
  return '未连接';
});
const totalPlayers = computed(() =>
  (status.value?.servers || []).reduce((n: number, s: any) => n + (s.players || 0), 0)
);
const liveServer = computed(() => {
  const list = status.value?.servers || [];
  return list[current.value] || { players: 0, playerList: [], running: false, name: '', instanceId: 0 };
});
const authPreview = computed(() => {
  const id = (cfg.value?.qq?.auth?.siteId || '').trim().replace(/^\/+|\/+$/g, '');
  if (!id) return '填上站点 ID 就会自动拼出查询与注册地址';
  return `查询 https://auth.mc-user.com:233/${id} · 注册 https://login.mc-user.com:233/${id}/register`;
});

const curSrv = computed<ServerCfg | null>(() => cfg.value?.servers?.[current.value] || null);

function newEvents(): ServerEvents {
  return { open: true, close: true, restart: false, offline: false, recover: false, join: false, quit: false, death: false, count: false };
}
function newBroadcast() {
  return { enabled: false, minutes: 30, text: '服务器 {服名} 正在运行，当前在线 {在线} 人：{玩家}' };
}
function newAlert() {
  return { enabled: false, keywords: ['Exception', 'crash', 'OutOfMemory'], cooldownMinutes: 10 };
}

function hostRequest(): any {
  const w = window as any;
  const r = w.mslxRequest || w.MSLX_API || w.mslxApi || (request as any);
  return r && typeof r.get === 'function' ? r : null;
}

function unwrap(res: any) {
  if (!res || typeof res !== 'object') return res;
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
  let raw: any;
  if (hr) {
    const opt = { requestToSlaveNode: false, withToken: true };
    raw = method === 'GET'
      ? await hr.get({ url: API + path }, opt)
      : await hr.post({ url: API + path, data: payload }, opt);
  } else {
    const token = localStorage.getItem('mslx-web-token') || '';
    const res = await fetch(API + path, {
      method,
      credentials: 'include',
      headers: { 'Content-Type': 'application/json', ...(token ? { 'x-user-token': token } : {}) },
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
    cfg.value!.qq.customCommands = cfg.value!.qq.customCommands || [];
    cfg.value!.qq.auth = cfg.value!.qq.auth || { siteId: '', apiRoot: '', registerUrl: '' };
    cfg.value!.servers.forEach((s) => {
      if (!s.events) s.events = newEvents();
      if (!s.broadcast) s.broadcast = newBroadcast();
      if (!s.alert) s.alert = newAlert();
      alertTexts.value[s.instanceId] = (s.alert.keywords || []).join('\n');
    });
    await Promise.all([loadRecent(), loadLogs(), loadBindings()]);
  } catch (e: any) {
    loadError.value = e?.message || String(e);
  } finally {
    loading.value = false;
  }
}

async function loadRecent() {
  try { recent.value = await api('/recent'); } catch { }
}
async function loadLogs() {
  try {
    const tail = await api(`/logs?after=${lastSeq.value}&count=120`);
    if (Array.isArray(tail) && tail.length) {
      logs.value = [...logs.value, ...tail].slice(-160);
      lastSeq.value = tail[tail.length - 1].seq;
    }
  } catch { }
}
async function loadBindings() {
  try {
    bindings.value = await api('/bindings');
    // 头像从通行证拿：后端解出皮肤贴图地址，这里按 8x8 的脸部区域裁剪显示
    bindings.value.forEach(async (b) => {
      if (!b?.openId) return;
      try {
        const r: any = await api(`/avatar?name=${encodeURIComponent(b.mc || '')}&uuid=${encodeURIComponent(b.mcUuid || '')}`);
        if (r?.skin) avatars.value[b.openId] = r.skin;
      } catch { }
    });
  } catch { }
}

async function refresh() {
  try { status.value = await api('/status'); } catch { }
  await Promise.all([loadLogs(), loadRecent()]);
}

function pushLog(text: string) {
  actionLog.value = [{ t: new Date().toLocaleTimeString(), text }, ...actionLog.value].slice(0, 12);
}

async function runAction(action: string, a = '', b = '', c = '') {
  const srv = liveServer.value;
  if (!srv?.instanceId) { MessagePlugin.warning('先选一台服务器'); return; }
  if (!srv.running) { MessagePlugin.warning('这台服没在运行'); return; }
  busy.value = action;
  try {
    const r: any = await api('/action', {
      method: 'POST',
      body: JSON.stringify({ instanceId: srv.instanceId, action, a, b, c }),
    });
    const out = r?.output ? r.output : (r?.silent ? '（命令已发出，没有回显）' : '（没有回显）');
    pushLog(`${r?.command || action}\n${out}`);
    MessagePlugin.success('已执行 ' + (r?.command || action));
    await refresh();
  } catch (e: any) {
    MessagePlugin.error(e?.message || '执行失败');
    pushLog(`失败：${e?.message || ''}`);
  } finally {
    busy.value = '';
  }
}

async function saveServer(s: ServerCfg) {
  savingSrv.value = s.instanceId;
  try {
    const payload: any = JSON.parse(JSON.stringify(s));
    if (alertTexts.value[s.instanceId] !== undefined) {
      payload.alert.keywords = alertTexts.value[s.instanceId]
        .split('\n').map((x) => x.trim()).filter(Boolean);
    }
    await api('/config/server', { method: 'POST', body: JSON.stringify({ server: payload }) });
    MessagePlugin.success('这台服务器的配置已保存（QQ 连接没动）');
    await refresh();
  } catch (e: any) {
    MessagePlugin.error(e?.message || '保存失败');
  } finally {
    savingSrv.value = 0;
  }
}

function addServer() {
  if (!cfg.value) return;
  const used = cfg.value.servers.map((s) => s.instanceId);
  const free = instances.value.find((i) => !used.includes(i.id));
  if (!free) { MessagePlugin.warning('所有实例都加过了'); return; }
  cfg.value.servers.push({
    instanceId: free.id, name: free.name, groupOpenId: '', channelId: '', syncCode: '',
    chatBridge: true, allowCmd: true, offlineMinutes: 10, restartWindow: 300, events: newEvents(),
    broadcast: newBroadcast(), alert: newAlert(),
  });
  alertTexts.value[free.id] = 'Exception\ncrash\nOutOfMemory';
  current.value = cfg.value.servers.length - 1;
  pane.value = 'wire';
  MessagePlugin.success('已加到列表，填完群 / 频道记得「保存这台」');
}

function removeServer(i: number) {
  if (!cfg.value) return;
  cfg.value.servers.splice(i, 1);
  if (current.value >= cfg.value.servers.length) current.value = Math.max(0, cfg.value.servers.length - 1);
}

async function saveConfig(restart = true) {
  if (!cfg.value) return;
  saving.value = true;
  try {
    cfg.value.qq.ownerOpenIds = ownerText.value.split('\n').map((x) => x.trim()).filter(Boolean);
    await api('/config', {
      method: 'POST',
      body: JSON.stringify({ config: cfg.value, appSecret: secretInput.value || '', restartGateway: restart }),
    });
    secretInput.value = '';
    MessagePlugin.success(restart ? '已保存，正在按新配置重连 QQ' : '已保存');
    await refresh();
  } catch (e: any) {
    MessagePlugin.error(e?.message || '保存失败');
  } finally {
    saving.value = false;
  }
}

async function restartGateway() {
  busy.value = 'gateway';
  try {
    await api('/gateway/restart', { method: 'POST', body: '{}' });
    MessagePlugin.success('已触发重连');
    await refresh();
  } catch (e: any) {
    MessagePlugin.error(e?.message || '重连失败');
  } finally {
    busy.value = '';
  }
}

async function reloadConfig() {
  busy.value = 'reload';
  try {
    const r: any = await api('/config/reload', { method: 'POST', body: '{}' });
    cfg.value = r.config;
    MessagePlugin.success('已重新读取插件配置');
    await refresh();
  } catch (e: any) {
    MessagePlugin.error(e?.message || '读取失败');
  } finally {
    busy.value = '';
  }
}

async function sendTest() {
  busy.value = 'test';
  try {
    const srv = curSrv.value;
    const r: any = await api('/test', {
      method: 'POST',
      body: JSON.stringify({ groupOpenId: srv?.groupOpenId || '', channelId: srv?.channelId || '', text: testText.value || '' }),
    });
    MessagePlugin.success(r?.sent ? '测试消息已发出' : '已提交');
  } catch (e: any) {
    MessagePlugin.error(e?.message || '发送失败');
  } finally {
    busy.value = '';
  }
}

async function removeBinding(openId: string) {
  try {
    await api('/bindings/remove', { method: 'POST', body: JSON.stringify({ openId }) });
    MessagePlugin.success('已解除绑定');
    await loadBindings();
  } catch (e: any) {
    MessagePlugin.error(e?.message || '操作失败');
  }
}

function addCustom() {
  cfg.value?.qq.customCommands.push({ name: '', cmd: '' });
}
function removeCustom(i: number) {
  cfg.value?.qq.customCommands.splice(i, 1);
}
function useTarget(t: any) {
  const srv = curSrv.value;
  if (!srv) return;
  if (t.kind === 'group') srv.groupOpenId = t.id;
  else if (t.kind === 'guild') srv.channelId = t.id;
  MessagePlugin.success('已填入，记得「保存这台」');
}

onMounted(async () => {
  await loadAll();
  timer = setInterval(refresh, 4000);
});
onUnmounted(() => { if (timer) clearInterval(timer); });
</script>

<template>
  <div class="mslx-page qq-page">
    <section class="hero design-card">
      <div>
        <div class="eyebrow">KAJIULI QQ BOT · {{ status?.qq?.selfName || 'QQ 官方机器人' }}</div>
        <h1>QQ Bot</h1>
        <p>QQ 机器人：群 / 频道里 @ 一下就能查状态、开服停服、管玩家；事件播报、定时播报、日志告警都在这一页配。</p>
      </div>
      <div class="hero-actions">
        <button class="button ghost" :disabled="busy === 'reload'" @click="reloadConfig">重新读配置</button>
        <button class="button primary" :disabled="busy === 'gateway'" @click="restartGateway">
          {{ busy === 'gateway' ? '连接中…' : '重连 QQ' }}
        </button>
      </div>
    </section>

    <section class="metrics">
      <article class="design-card">
        <span>QQ 连接</span>
        <strong class="qq-state" :class="{ ok: online }">{{ statusText }}</strong>
        <small>{{ status?.qq?.error || (online ? '长连接正常' : '填好 AppID / Secret 后自动连') }}</small>
      </article>
      <article class="design-card"><span>在线玩家</span><strong>{{ totalPlayers }}</strong><small>所有已接服合计</small></article>
      <article class="design-card"><span>已接服务器</span><strong>{{ cfg?.servers?.length || 0 }}</strong><small>MSLX 实例</small></article>
      <article class="design-card">
        <span>收 / 发消息</span><strong>{{ status?.stats?.msgsIn || 0 }}</strong>
        <small>发出 {{ status?.stats?.msgsOut || 0 }} · 指令 {{ status?.stats?.cmds || 0 }}</small>
      </article>
    </section>

    <nav class="section-tabs design-card">
      <button :class="{ active: tab === 'servers' }" @click="tab = 'servers'">服务器</button>
      <button :class="{ active: tab === 'bot' }" @click="tab = 'bot'">机器人设置</button>
      <button :class="{ active: tab === 'bindings' }" @click="tab = 'bindings'">绑定 <b>{{ bindings.length }}</b></button>
      <button :class="{ active: tab === 'guide' }" @click="tab = 'guide'">使用指引</button>
    </nav>

    <div v-if="loading" class="empty large design-card">
      <div>⏳</div><h3>正在读取插件配置…</h3><p>稍等一下</p>
    </div>

    <div v-else-if="loadError" class="empty large design-card">
      <div>⚠️</div><h3>配置读取失败</h3><p>{{ loadError }}</p>
      <button class="button primary" @click="loadAll">重试</button>
    </div>

    <!-- 服务器 -->
    <main v-else-if="tab === 'servers'" class="workspace">
      <aside class="instance-rail design-card">
        <div class="rail-title">
          <div><span>已接服务器</span><small>{{ cfg?.servers?.length || 0 }} 台 · 点一下切换</small></div>
          <button class="icon-button" title="刷新" @click="refresh">↻</button>
        </div>
        <button
          v-for="(s, i) in cfg?.servers || []"
          :key="s.instanceId"
          class="instance-button"
          :class="{ active: current === i }"
          @click="current = i"
        >
          <span class="status-dot" :class="status?.servers?.[i]?.running ? 'stopped' : 'running'"></span>
          <span>
            <strong>{{ s.name || ('实例 ' + s.instanceId) }}</strong>
            <small>{{ status?.servers?.[i]?.running ? (status?.servers?.[i]?.players || 0) + ' 人在线' : '离线' }} · #{{ s.instanceId }}</small>
          </span>
          <i>›</i>
        </button>
        <div v-if="!cfg?.servers?.length" class="empty compact">还没接服务器</div>
        <button class="button ghost add-server" @click="addServer">＋ 添加服务器</button>
      </aside>

      <section class="instance-panel design-card">
        <header class="instance-head">
          <div>
            <div class="head-line">
              <h2>{{ liveServer.name || '未选择' }}</h2>
              <span class="status-pill" :class="liveServer.running ? 'running' : 'stopped'">{{ liveServer.running ? '正在运行' : '已停止' }}</span>
            </div>
            <p>实例 #{{ liveServer.instanceId }} · 群 {{ curSrv?.groupOpenId || '未绑定' }} · 频道 {{ curSrv?.channelId || '未绑定' }}</p>
          </div>
          <div class="release-badge"><small>在线玩家</small><strong>{{ liveServer.players || 0 }}</strong></div>
        </header>

        <div class="panel-tabs">
          <button :class="{ active: pane === 'overview' }" @click="pane = 'overview'">总览</button>
          <button :class="{ active: pane === 'admin' }" @click="pane = 'admin'">玩家与指令</button>
          <button :class="{ active: pane === 'wire' }" @click="pane = 'wire'">群 / 频道接线</button>
          <button :class="{ active: pane === 'events' }" @click="pane = 'events'">事件播报</button>
          <button :class="{ active: pane === 'push' }" @click="pane = 'push'">定时与告警</button>
        </div>

        <div v-if="!curSrv" class="empty compact">先在左边选一台服务器，或者点「添加服务器」</div>

        <!-- 总览 -->
        <div v-else-if="pane === 'overview'" class="content-card">
          <div class="card-heading">
            <div><h3>在线玩家</h3><p>点玩家名可以快速填进「玩家与指令」的表单。</p></div>
            <button class="button ghost" :disabled="!!busy" @click="runAction('list')">刷新列表</button>
          </div>
          <div class="player-chips">
            <button v-for="p in liveServer.playerList || []" :key="p" class="chip" @click="who = p; pane = 'admin'">{{ p }}</button>
            <span v-if="!(liveServer.playerList || []).length" class="muted-line">现在没有玩家在线</span>
          </div>

          <div class="card-heading section-gap">
            <div><h3>发消息测试</h3><p>往这台服绑定的群 / 频道发一条消息，确认通路。</p></div>
          </div>
          <div class="action-row">
            <input v-model="testText" class="flat-input" placeholder="留空就发默认的测试文案" />
            <div><button class="button primary" :disabled="busy === 'test'" @click="sendTest">发送</button></div>
          </div>

          <div class="card-heading section-gap">
            <div><h3>插件日志</h3><p>最新 12 条，排在最上面的是最新的。</p></div>
          </div>
          <div class="log-box">
            <div v-for="l in logs.slice(-12).reverse()" :key="l.seq" class="log-line">
              <span class="log-time">{{ l.clock }}</span>
              <span class="log-msg" :class="l.level">{{ l.message }}</span>
            </div>
            <div v-if="!logs.length" class="muted-line">还没有日志</div>
          </div>
        </div>

        <!-- 玩家与指令 -->
        <div v-else-if="pane === 'admin'" class="content-card">
          <div class="card-heading">
            <div><h3>玩家管理</h3><p>按钮走的是白名单命令，参数先校验再发到控制台。</p></div>
          </div>
          <div class="form-grid">
            <label><span>玩家名</span><input v-model="who" placeholder="Steve" /></label>
            <label><span>理由（踢 / 封可选）</span><input v-model="reason" placeholder="刷屏 / 作弊…" /></label>
          </div>
          <div class="action-row">
            <span class="muted-line">在线管理</span>
            <div>
              <button class="button ghost" :disabled="!!busy" @click="runAction('kick', who, reason)">踢出</button>
              <button class="button ghost" :disabled="!!busy" @click="runAction('ban', who, reason)">封禁</button>
              <button class="button ghost" :disabled="!!busy" @click="runAction('pardon', who)">解封</button>
            </div>
          </div>
          <div class="action-row">
            <span class="muted-line">白名单</span>
            <div>
              <button class="button ghost" :disabled="!!busy" @click="runAction('whitelist_add', who)">加入</button>
              <button class="button ghost" :disabled="!!busy" @click="runAction('whitelist_remove', who)">移出</button>
              <button class="button ghost" :disabled="!!busy" @click="runAction('whitelist_list')">查看</button>
              <button class="button ghost" :disabled="!!busy" @click="runAction('whitelist_reload')">重载</button>
            </div>
          </div>
          <div class="action-row">
            <span class="muted-line">权限（OP）</span>
            <div>
              <button class="button ghost" :disabled="!!busy" @click="runAction('op', who)">设为管理</button>
              <button class="button ghost" :disabled="!!busy" @click="runAction('deop', who)">取消管理</button>
            </div>
          </div>

          <div class="card-heading section-gap">
            <div><h3>玩家操作</h3><p>游戏模式、给物品、传送都用上面填的玩家名。</p></div>
          </div>
          <div class="form-grid">
            <label><span>游戏模式</span>
              <select v-model="mode">
                <option value="survival">生存 survival</option>
                <option value="creative">创造 creative</option>
                <option value="adventure">冒险 adventure</option>
                <option value="spectator">旁观 spectator</option>
              </select>
            </label>
            <label><span>物品 ID</span><input v-model="item" placeholder="minecraft:diamond" /></label>
            <label><span>数量</span><input v-model="itemCount" placeholder="1" /></label>
            <label><span>传送目标（玩家名或 x y z）</span><input v-model="target" placeholder="Steve 或 0 64 0" /></label>
          </div>
          <div class="action-row">
            <span class="muted-line">玩家操作</span>
            <div>
              <button class="button ghost" :disabled="!!busy" @click="runAction('gamemode', who, mode)">切换模式</button>
              <button class="button ghost" :disabled="!!busy" @click="runAction('give', who, item, itemCount)">给物品</button>
              <button class="button ghost" :disabled="!!busy" @click="runAction('tp', who, target)">传送</button>
            </div>
          </div>

          <div class="card-heading section-gap">
            <div><h3>世界与维护</h3><p>时间、天气、保存、公屏公告、TPS。</p></div>
          </div>
          <div class="form-grid">
            <label><span>时间</span>
              <select v-model="timeVal">
                <option value="day">白天 day</option>
                <option value="noon">正午 noon</option>
                <option value="night">夜晚 night</option>
                <option value="midnight">午夜 midnight</option>
              </select>
            </label>
            <label><span>天气</span>
              <select v-model="weatherVal">
                <option value="clear">晴 clear</option>
                <option value="rain">雨 rain</option>
                <option value="thunder">雷雨 thunder</option>
              </select>
            </label>
            <label class="span-2"><span>公屏公告</span><input v-model="sayText" placeholder="今晚 20:00 例行维护" /></label>
          </div>
          <div class="action-row">
            <span class="muted-line">世界与维护</span>
            <div>
              <button class="button ghost" :disabled="!!busy" @click="runAction('time', timeVal)">设置时间</button>
              <button class="button ghost" :disabled="!!busy" @click="runAction('weather', weatherVal)">设置天气</button>
              <button class="button ghost" :disabled="!!busy" @click="runAction('save')">保存世界</button>
              <button class="button ghost" :disabled="!!busy" @click="runAction('say', sayText)">发公告</button>
              <button class="button ghost" :disabled="!!busy" @click="runAction('tps')">看 TPS</button>
            </div>
          </div>

          <div v-if="actionLog.length" class="notice section-gap">
            <div class="log-box inline">
              <div v-for="(a, i) in actionLog" :key="i" class="log-line">
                <span class="log-time">{{ a.t }}</span>
                <span class="log-msg">{{ a.text }}</span>
              </div>
            </div>
          </div>
          <div v-else class="notice section-gap">执行结果会显示在这里。</div>
        </div>

        <!-- 接线 -->
        <div v-else-if="pane === 'wire'" class="content-card">
          <div class="card-heading">
            <div><h3>{{ curSrv.name || ('实例 ' + curSrv.instanceId) }} 的接线</h3><p>一个群 / 频道只接一台服，保存时会自动清掉别的服上重复的 ID。</p></div>
          </div>
          <div class="form-grid">
            <label><span>群 openid（群里 @ 机器人 + 播报）</span><input v-model="curSrv.groupOpenId" placeholder="留空就是不在群里用" /></label>
            <label><span>频道 ID（频道 @ 机器人 + 播报）</span><input v-model="curSrv.channelId" placeholder="留空就是不在频道里用" /></label>
            <label><span>同步码（玩家发「同步码」能查到）</span><input v-model="curSrv.syncCode" placeholder="SYNC-001" /></label>
            <label><span>显示名（QQ 里叫它什么）</span><input v-model="curSrv.name" placeholder="主服务器" /></label>
          </div>
          <div class="action-row">
            <span class="muted-line">权限</span>
            <div>
              <label class="inline-check"><input type="checkbox" v-model="curSrv.chatBridge" /> 游戏聊天互通到 QQ</label>
              <label class="inline-check"><input type="checkbox" v-model="curSrv.allowCmd" /> 允许群里执行命令</label>
            </div>
          </div>

          <div class="card-heading section-gap">
            <div><h3>最近收到的群 / 频道</h3><p>点一下直接填进上面的输入框。</p></div>
            <button class="button ghost" @click="loadRecent">刷新</button>
          </div>
          <div class="recent-row">
            <button v-for="t in recent" :key="t.kind + t.id" class="chip wide" @click="useTarget(t)">
              {{ t.name || t.id }}
              <em>{{ t.kind === 'group' ? '群' : t.kind === 'guild' ? '频道' : '单聊' }} · {{ t.hits }}</em>
            </button>
            <span v-if="!recent.length" class="muted-line">还没收到过消息，先在群里 @ 一下机器人</span>
          </div>

          <div class="action-row">
            <span class="unsaved">改完记得保存</span>
            <div>
              <button class="button ghost" :disabled="savingSrv === curSrv.instanceId" @click="saveServer(curSrv)">保存这台</button>
              <button class="button ghost" @click="removeServer(current)">移除这台</button>
            </div>
          </div>
        </div>

        <!-- 事件 -->
        <div v-else-if="pane === 'events'" class="content-card">
          <div class="card-heading">
            <div><h3>事件播报</h3><p>勾上的事件会播报到这台服绑定的群 / 频道。</p></div>
          </div>
          <div class="check-grid">
            <label class="check"><input type="checkbox" v-model="curSrv.events.open" /> 开服</label>
            <label class="check"><input type="checkbox" v-model="curSrv.events.close" /> 停服</label>
            <label class="check"><input type="checkbox" v-model="curSrv.events.restart" /> 重启</label>
            <label class="check"><input type="checkbox" v-model="curSrv.events.offline" /> 意外掉线</label>
            <label class="check"><input type="checkbox" v-model="curSrv.events.recover" /> 恢复在线</label>
            <label class="check"><input type="checkbox" v-model="curSrv.events.join" /> 玩家加入</label>
            <label class="check"><input type="checkbox" v-model="curSrv.events.quit" /> 玩家离开</label>
            <label class="check"><input type="checkbox" v-model="curSrv.events.death" /> 玩家死亡</label>
            <label class="check"><input type="checkbox" v-model="curSrv.events.count" /> 在线人数变化</label>
          </div>
          <div class="form-grid section-gap-sm">
            <label><span>掉线判定（分钟）</span><input type="number" v-model.number="curSrv.offlineMinutes" /></label>
            <label><span>提前提醒重启（秒）</span><input type="number" v-model.number="curSrv.restartWindow" /></label>
          </div>
          <div class="action-row">
            <span class="unsaved">改完记得保存</span>
            <div><button class="button primary" :disabled="savingSrv === curSrv.instanceId" @click="saveServer(curSrv)">保存这台</button></div>
          </div>
        </div>

        <!-- 定时与告警 -->
        <div v-else class="content-card">
          <div class="card-heading">
            <div><h3>定时播报</h3><p>每隔几分钟往群里发一条在线情况，服务器没运行时不发。</p></div>
            <label class="check"><input type="checkbox" v-model="curSrv.broadcast.enabled" /> 启用</label>
          </div>
          <div class="form-grid">
            <label><span>间隔分钟</span><input type="number" v-model.number="curSrv.broadcast.minutes" /></label>
            <label><span>可用占位符</span><input value="{服名} {在线} {玩家} {时间}" disabled /></label>
            <label class="span-2"><span>播报内容</span><input v-model="curSrv.broadcast.text" placeholder="服务器 {服名} 正在运行，当前在线 {在线} 人" /></label>
          </div>

          <div class="card-heading section-gap">
            <div><h3>日志关键词告警</h3><p>日志里出现这些词就播报（忽略大小写），同一个词有冷却时间。</p></div>
            <label class="check"><input type="checkbox" v-model="curSrv.alert.enabled" /> 启用</label>
          </div>
          <div class="form-grid">
            <label class="span-2"><span>关键词（一行一个）</span>
              <textarea v-model="alertTexts[curSrv.instanceId]" rows="4" placeholder="Exception&#10;crash&#10;OutOfMemory"></textarea>
            </label>
            <label><span>同一关键词冷却（分钟）</span><input type="number" v-model.number="curSrv.alert.cooldownMinutes" /></label>
          </div>
          <div class="notice warning">别把「INFO」这类高频词填进去，不然群里会被刷屏。</div>
          <div class="action-row">
            <span class="unsaved">改完记得保存</span>
            <div><button class="button primary" :disabled="savingSrv === curSrv.instanceId" @click="saveServer(curSrv)">保存这台</button></div>
          </div>
        </div>
      </section>
    </main>

    <!-- 机器人设置 -->
    <main v-else-if="tab === 'bot'" class="single-panel design-card">
      <div class="page-heading">
        <div><span class="eyebrow">CONFIG</span><h2>机器人设置</h2><p>QQ 开放平台的 AppID / Secret，以及权限、自定义命令、通行证地址。</p></div>
        <button class="button primary" :disabled="saving" @click="saveConfig(true)">{{ saving ? '保存中…' : '保存并连接' }}</button>
      </div>

      <div class="content-card inner">
        <div class="form-grid">
          <label><span>AppID</span><input v-model="cfg!.qq.appId" placeholder="1906681989" /></label>
          <label><span>AppSecret（留空表示不改）</span><input v-model="secretInput" type="password" placeholder="不改就留空" /></label>
          <label class="span-2"><span>服主 openid（一行一个，留空不锁权限）</span><textarea v-model="ownerText" rows="3"></textarea></label>
          <label><span>事件订阅位（Intents）</span><input type="number" v-model.number="cfg!.qq.intents" /></label>
          <label><span>通行证站点 ID（只填这一段）</span><input v-model="cfg!.qq.auth.siteId" placeholder="d20f1ab9de1a11f09215e04acd26563f" /></label>
          <label class="span-2"><span>自动生成的两个地址（只读）</span><input :value="authPreview" disabled /></label>
        </div>
        <div class="action-row">
          <span class="muted-line">回复与权限</span>
          <div>
            <label class="inline-check"><input type="checkbox" v-model="cfg!.qq.showServerTag" /> 回复带「来自某服」前缀</label>
            <label class="inline-check"><input type="checkbox" v-model="cfg!.qq.customOwnerOnly" /> 自定义命令仅服主可用</label>
          </div>
        </div>
      </div>

      <div class="content-card inner section-gap">
        <div class="card-heading">
          <div><h3>自定义命令</h3><p>玩家在群里发触发词，就执行对应的游戏命令。</p></div>
          <button class="button ghost" @click="addCustom">＋ 新增</button>
        </div>
        <div class="custom-list">
          <div v-for="(c, i) in cfg!.qq.customCommands" :key="i" class="custom-item">
            <input v-model="c.name" placeholder="触发词，例如 打卡" />
            <input v-model="c.cmd" placeholder="游戏命令，例如 say 打卡成功" />
            <button class="danger-button" @click="removeCustom(i)">删除</button>
          </div>
          <div v-if="!cfg!.qq.customCommands.length" class="muted-line">还没有自定义命令</div>
        </div>
      </div>

      <div class="action-row">
        <span class="muted-line">配置来源：{{ status?.configSource === 'panel' ? 'MSLX 插件配置' : '数据目录副本' }}</span>
        <div>
          <button class="button ghost" @click="saveConfig(false)">仅保存</button>
          <button class="button primary" :disabled="saving" @click="saveConfig(true)">保存并重连</button>
        </div>
      </div>
    </main>

    <!-- 绑定 -->
    <main v-else-if="tab === 'bindings'" class="single-panel design-card">
      <div class="page-heading">
        <div><span class="eyebrow">QQ ↔ 游戏名</span><h2>绑定关系</h2><p>玩家在群里发「绑定 游戏名」就能绑上；这里可以撤销。</p></div>
        <button class="button ghost" @click="loadBindings">刷新</button>
      </div>
      <div class="code-grid">
        <article v-for="b in bindings" :key="b.openId" class="code-card design-card">
          <div class="code-icon head">
            <template v-if="avatars[b.openId]">
              <img class="skin-face" :src="avatars[b.openId]" alt="" />
              <img class="skin-hat" :src="avatars[b.openId]" alt="" />
            </template>
            <span v-else>{{ (b.mc || '?').slice(0, 1).toUpperCase() }}</span>
          </div>
          <div>
            <div class="code-name"><strong>{{ b.mc || '未绑定' }}</strong><span class="enabled">{{ b.qqName || 'QQ 用户' }}</span></div>
            <p>{{ b.openId }}</p>
            <small>{{ b.at ? new Date(b.at * 1000).toLocaleString() : '' }}</small>
          </div>
          <div class="code-actions"><button class="danger-button" @click="removeBinding(b.openId)">解除</button></div>
        </article>
        <div v-if="!bindings.length" class="empty large"><div>🔗</div><h3>还没有绑定</h3><p>让玩家在群里 @ 机器人 发「绑定 他的游戏名」</p></div>
      </div>
    </main>

    <!-- 指引 -->
    <main v-else class="single-panel guide design-card">
      <div class="page-heading">
        <div><span class="eyebrow">QUICK START</span><h2>四步接上 QQ</h2><p>机器人已经在跑；剩下的是把聊天入口和服务器接起来。</p></div>
        <button class="button ghost" @click="reloadConfig">重新读配置</button>
      </div>
      <div class="guide-grid">
        <article><b>01</b><h3>填 AppID / Secret</h3><p>QQ 开放平台 → 机器人 → 开发设置里取，填到「机器人设置」保存并连接。</p></article>
        <article><b>02</b><h3>把群接进来</h3><p>先在群里 @ 机器人 发「我是谁」，再回「服务器 → 群 / 频道接线」点最近目标直接填。</p></article>
        <article><b>03</b><h3>配播报</h3><p>「事件播报」勾开服 / 停服 / 玩家进出，「定时与告警」加关键词，群里就自动播报。</p></article>
        <article><b>04</b><h3>群里就能用</h3><p>@机器人 发「帮助」看全部指令：状态、玩家、白名单、踢封、tps、播报…</p></article>
      </div>
      <div class="source-card">
        <div>
          <span>玩家在群里 @ 机器人 发这句</span>
          <strong>帮助</strong>
          <small>服主还能用：白名单 / 踢 / 封 / 解封 / tps / 播报 / 开服 / 停服 / 重启</small>
        </div>
        <button class="button primary" @click="tab = 'servers'">去接线</button>
      </div>
    </main>
  </div>
</template>

<style scoped src="./qq-theme-light.css"></style>
<style src="./qq-theme-dark.css"></style>
<style scoped>
.qq-state { font-size: 18px !important; }
.qq-state.ok { color: #22a06b; }
.player-chips { display: flex; flex-wrap: wrap; gap: 7px; margin-top: 12px; }
/* 玩家头像：皮肤是双层的。
   底层脸在 (8,8) 的 8x8 区域；帽子层（第二层，带透明）在 (40,8) 的 8x8。
   两张图都放大 8 倍再平移，把对应区域怼到左上角，帽子层盖在脸上才是真正的头像。 */
.code-icon.head {
  position: relative; display: block; width: 40px; height: 40px; padding: 0;
  overflow: hidden; border-radius: 10px; background: var(--brand-light); line-height: 40px;
}
.code-icon.head .skin-face,
.code-icon.head .skin-hat {
  position: absolute; top: 0; left: 0; width: 40px; height: 40px;
  image-rendering: pixelated; transform-origin: 0 0;
}
.code-icon.head .skin-face { transform: translate(-40px, -40px) scale(8); }
.code-icon.head .skin-hat { transform: translate(-200px, -40px) scale(8); }
.chip {
  padding: 6px 11px; border: 1px solid var(--line); border-radius: 999px;
  background: var(--page); color: var(--text); font-size: 12px; cursor: pointer;
}
.chip:hover { border-color: var(--brand); color: var(--brand); background: var(--brand-light); }
.chip.wide { border-radius: 10px; }
.chip em { margin-left: 6px; color: var(--muted); font-style: normal; font-size: 11px; }
.muted-line { color: var(--muted); font-size: 12px; }
.section-gap { margin-top: 24px; }
.section-gap-sm { margin-top: 14px; }
.flat-input {
  flex: 1; height: 38px; padding: 0 11px; border: 1px solid var(--line);
  border-radius: 8px; background: var(--surface); color: var(--text);
}
.log-box {
  margin-top: 10px; max-height: 250px; overflow: auto; padding: 10px 12px;
  border: 1px solid var(--line); border-radius: 12px; background: var(--page);
}
.log-box.inline { max-height: 200px; padding: 0; border: 0; background: transparent; }
.log-line { display: flex; gap: 9px; padding: 3px 0; font-size: 12px; line-height: 1.5; }
.log-time { flex: 0 0 62px; color: var(--muted); font-family: ui-monospace, monospace; font-size: 11px; }
.log-msg { flex: 1; white-space: pre-wrap; word-break: break-all; }
.log-msg.warn { color: #e37318; }
.log-msg.error { color: #c62f3a; }
.log-msg.debug { color: var(--muted); }
.check-grid { display: grid; grid-template-columns: repeat(3, 1fr); gap: 10px; margin-top: 16px; }
.check {
  display: flex; gap: 8px; align-items: center; padding: 9px 12px;
  border: 1px solid var(--line); border-radius: 10px; background: var(--page);
  font-size: 13px; cursor: pointer;
}
.check input, .inline-check input { width: 16px; height: 16px; margin: 0; accent-color: var(--brand); }
.inline-check { display: inline-flex; gap: 7px; align-items: center; margin-left: 12px; color: var(--muted); font-size: 12px; }
.recent-row { display: flex; flex-wrap: wrap; gap: 8px; margin-top: 12px; }
.custom-list { display: flex; flex-direction: column; gap: 8px; margin-top: 14px; }
.custom-item { display: grid; grid-template-columns: 200px 1fr auto; gap: 9px; align-items: center; }
.custom-item input {
  height: 36px; padding: 0 11px; border: 1px solid var(--line);
  border-radius: 8px; background: var(--surface); color: var(--text);
}
.add-server { width: 100%; margin-top: 10px; }
.content-card.inner { padding: 20px 0 0; }
textarea {
  padding: 9px 11px; border: 1px solid var(--line); border-radius: 8px;
  background: var(--surface); color: var(--text); font: inherit; font-size: 13px; resize: vertical;
}
.span-2 { grid-column: 1 / -1; }
input[disabled] { opacity: .65; }
/* ===== 手机端适配 ===== */
@media (max-width: 760px) {
  .mslx-page.qq-page { padding: 10px 10px 26px; }
  .metrics { grid-template-columns: 1fr 1fr; gap: 9px; }
  .metrics article { padding: 13px 14px; }
  .metrics strong { font-size: 21px; }
  .qq-state { font-size: 15px !important; line-height: 1.4; }
  .section-tabs { width: 100%; overflow-x: auto; -webkit-overflow-scrolling: touch; }
  .section-tabs button { flex: 0 0 auto; padding: 9px 13px; }

  /* 左列表在手机上变成横向可滑动的一条 */
  .workspace { grid-template-columns: 1fr; gap: 10px; }
  .instance-rail { display: flex; flex-direction: row; gap: 7px; overflow-x: auto; padding: 9px; }
  .rail-title { min-width: 120px; padding: 4px 6px; }
  .instance-button { min-width: 178px; padding: 10px; }
  .add-server { min-width: 132px; width: auto; margin-top: 0; align-self: center; }

  .instance-head { padding: 15px 16px; gap: 10px; }
  .head-line h2 { font-size: 18px; }
  .instance-head p { max-width: 100%; font-size: 11px; }
  .panel-tabs { overflow-x: auto; padding: 0; -webkit-overflow-scrolling: touch; }
  .panel-tabs button { padding: 13px 12px; font-size: 13px; white-space: nowrap; }

  .content-card, .files-section { padding: 15px; }
  .single-panel { padding: 16px; }
  .form-grid { grid-template-columns: 1fr; gap: 12px; margin-top: 14px; }
  .check-grid { grid-template-columns: 1fr 1fr; gap: 8px; }
  .custom-item { grid-template-columns: 1fr; }

  /* 操作行：标签在上、按钮铺满两列，方便手指点 */
  .action-row { flex-direction: column; align-items: stretch; gap: 9px; margin-top: 14px; }
  .action-row > div { display: flex; flex-wrap: wrap; gap: 8px; }
  .action-row > div .button { flex: 1 1 calc(50% - 8px); min-height: 42px; padding: 0 10px; }
  .action-row > .button { width: 100%; min-height: 42px; }
  .inline-check { margin: 0 10px 6px 0; min-height: 28px; }
  .flat-input { width: 100%; flex: 1 1 100%; }
  .add-server { width: 100%; }

  .log-box { max-height: 210px; padding: 8px 10px; }
  .log-time { flex-basis: 52px; font-size: 10px; }
  .log-line { font-size: 11px; }
  .chip { padding: 8px 12px; }
  .recent-row { gap: 7px; }
  .code-grid { grid-template-columns: 1fr; }
  .code-card { grid-template-columns: 34px 1fr; row-gap: 8px; }
  .code-card .code-actions { grid-column: 2; justify-self: start; }
  .code-actions .danger-button { min-height: 34px; }
  .guide-grid { grid-template-columns: 1fr; }
  .source-card { flex-direction: column; align-items: flex-start; gap: 12px; }
  .source-card .button { width: 100%; }

  /* 输入框 16px：手机上不会被强制放大 */
  input, select, textarea, .flat-input { font-size: 16px; }
  .form-grid input, .form-grid select { height: 42px; }
  .button { min-height: 40px; }
}

@media (max-width: 420px) {
  .metrics { grid-template-columns: 1fr 1fr; }
  .check-grid { grid-template-columns: 1fr; }
  .action-row > div .button { flex: 1 1 100%; }
}
</style>
