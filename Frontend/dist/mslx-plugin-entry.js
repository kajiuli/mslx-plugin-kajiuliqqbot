(function(){"use strict";try{if(typeof document<"u"){var a=document.createElement("style");a.appendChild(document.createTextNode('@unocss;.qq-theme[data-v-3dd8affe]{--qq-bg: #F7FBFF;--qq-card: #FFFFFF;--qq-primary: #2A6FD6;--qq-primary-dark: #1F5CB8;--qq-ink: #14304D;--qq-sub: #5F7C99;--qq-border: #C9DFF5;--qq-border-strong: #A9BFD4;--qq-soft: #F2F8FF;--qq-chip: #C6E4FF;--qq-chip-soft: #E3F1FF;--qq-accent: #FFEFB0;--qq-ok: #2BA471;--qq-err: #C0504D;position:relative;display:flex;flex-direction:column;gap:16px;padding:20px 20px 40px;border-radius:20px;background:radial-gradient(640px 320px at 100% 0%,#e3f1ff,#e3f1ff00 70%),radial-gradient(520px 260px at 0% 100%,#f2f8ff,#f2f8ff00 70%),var(--qq-bg);color:var(--qq-ink);font-family:Microsoft YaHei,微软雅黑,PingFang SC,system-ui,sans-serif;overflow:hidden}.qq-theme[data-v-3dd8affe]:before{content:"";position:absolute;inset:0 0 auto;height:4px;background:var(--qq-primary)}.card[data-v-3dd8affe]{position:relative;background:var(--qq-card);border:1px solid var(--qq-border);border-radius:16px;padding:20px;box-shadow:0 1px 2px #14304d0a}.hero[data-v-3dd8affe]{border-color:var(--qq-chip);overflow:hidden}.hero[data-v-3dd8affe]:after,.card[data-v-3dd8affe]:after{content:"";position:absolute;right:-56px;bottom:-70px;width:180px;height:180px;border-radius:50%;background:radial-gradient(circle at 50% 50%,#2a6fd61f,#2a6fd60f 62%,#2a6fd600 72%);pointer-events:none}.hero[data-v-3dd8affe]:before{content:"";position:absolute;left:-90px;top:-120px;width:320px;height:320px;border-radius:50%;background:radial-gradient(circle at 50% 50%,#c6e4ff8c,#c6e4ff38 58%,#c6e4ff00 70%);pointer-events:none}.stat[data-v-3dd8affe]{position:relative;overflow:hidden}.stat[data-v-3dd8affe]:after{content:"";position:absolute;right:-26px;bottom:-34px;width:86px;height:86px;border-radius:50%;background:radial-gradient(circle at 50% 50%,#2a6fd61a,#2a6fd600 70%);pointer-events:none}.hero-top[data-v-3dd8affe]{display:flex;flex-wrap:wrap;align-items:center;gap:10px}.hero-title[data-v-3dd8affe]{font-size:19px;font-weight:800;letter-spacing:.5px;margin:0}.hero-meta[data-v-3dd8affe]{font-size:12px;color:var(--qq-sub)}.hero-actions[data-v-3dd8affe]{display:flex;gap:8px;margin-left:auto}.dot[data-v-3dd8affe]{width:9px;height:9px;border-radius:50%}.dot-ok[data-v-3dd8affe]{background:var(--qq-ok);box-shadow:0 0 0 3px #2ba47129}.dot-err[data-v-3dd8affe]{background:var(--qq-err);box-shadow:0 0 0 3px #c0504d29}.dot-idle[data-v-3dd8affe]{background:var(--qq-border-strong)}.err-text[data-v-3dd8affe]{margin:10px 0 0;font-size:12px;color:var(--qq-err);word-break:break-all;background:#c0504d0f;border-left:3px solid var(--qq-err);border-radius:6px;padding:8px 10px}.stat-grid[data-v-3dd8affe]{display:grid;grid-template-columns:repeat(5,minmax(0,1fr));gap:10px;margin-top:16px}@media(max-width:860px){.stat-grid[data-v-3dd8affe]{grid-template-columns:repeat(2,minmax(0,1fr))}}.stat[data-v-3dd8affe]{background:var(--qq-soft);border-radius:12px;padding:12px 14px;border:1px solid #E3F1FF}.stat-num[data-v-3dd8affe]{font-size:21px;font-weight:800;color:var(--qq-primary);line-height:1.2}.stat-label[data-v-3dd8affe]{font-size:11px;color:var(--qq-sub);margin-top:3px}.card-head[data-v-3dd8affe]{display:flex;align-items:center;gap:10px;margin-bottom:6px}.card-head h2[data-v-3dd8affe]{font-size:16px;font-weight:800;margin:0}.bar[data-v-3dd8affe]{width:4px;height:18px;border-radius:4px;background:var(--qq-primary);display:inline-block}.hint[data-v-3dd8affe]{font-size:12px;line-height:1.8;color:var(--qq-sub);margin:4px 0 0}.note[data-v-3dd8affe]{font-size:12px;line-height:1.7;color:#7a5b00;background:var(--qq-accent);border-radius:8px;padding:8px 10px;margin:12px 0 0}.link[data-v-3dd8affe]{color:var(--qq-primary);text-decoration:none;font-weight:600}.link[data-v-3dd8affe]:hover{text-decoration:underline}.field[data-v-3dd8affe]{display:flex;flex-direction:column;gap:6px;font-size:13px}.field>span[data-v-3dd8affe]{color:var(--qq-sub)}.field-inline[data-v-3dd8affe]{display:flex;align-items:center;gap:8px}.field-label[data-v-3dd8affe]{font-size:13px;font-weight:700;color:var(--qq-ink);margin:4px 0 8px}.grid-2[data-v-3dd8affe]{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:14px;margin-top:12px}@media(max-width:780px){.grid-2[data-v-3dd8affe]{grid-template-columns:1fr}}.input[data-v-3dd8affe]{width:100%;border:1px solid var(--qq-border);background:#fff;color:var(--qq-ink);border-radius:10px;padding:9px 11px;font-size:13px;outline:none;font-family:inherit;transition:border-color .15s,box-shadow .15s}.input[data-v-3dd8affe]::placeholder{color:#a9bfd4}.input[data-v-3dd8affe]:focus{border-color:var(--qq-primary);box-shadow:0 0 0 3px #2a6fd61f}.mono[data-v-3dd8affe]{font-family:ui-monospace,Consolas,monospace;font-size:12px}.grow[data-v-3dd8affe]{flex:1;min-width:160px}.w-40[data-v-3dd8affe]{width:160px}.w-42[data-v-3dd8affe]{width:170px}.w-48[data-v-3dd8affe]{width:200px}.h-24[data-v-3dd8affe]{height:96px;resize:vertical}.check-list[data-v-3dd8affe]{display:flex;flex-direction:column;gap:8px}.check-list.center[data-v-3dd8affe]{justify-content:center}.check-grid[data-v-3dd8affe]{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:8px}@media(max-width:780px){.check-grid[data-v-3dd8affe]{grid-template-columns:repeat(2,minmax(0,1fr))}}.check[data-v-3dd8affe]{display:inline-flex;align-items:center;gap:8px;font-size:13px;color:var(--qq-ink);cursor:pointer}.check input[data-v-3dd8affe]{accent-color:var(--qq-primary);width:14px;height:14px}.actions-row[data-v-3dd8affe]{display:flex;flex-wrap:wrap;align-items:center;gap:10px;margin-top:16px}.btn-primary[data-v-3dd8affe]{border:none;border-radius:10px;padding:9px 18px;font-size:13px;font-weight:700;font-family:inherit;color:#fff;background:linear-gradient(180deg,#3A7EE4 0%,var(--qq-primary) 100%);box-shadow:0 2px 6px #2a6fd640;cursor:pointer}.btn-primary[data-v-3dd8affe]:hover{background:linear-gradient(180deg,#2A6FD6 0%,var(--qq-primary-dark) 100%)}.btn-primary[data-v-3dd8affe]:disabled{opacity:.55;cursor:default;box-shadow:none}.btn-ghost[data-v-3dd8affe]{border:1px solid var(--qq-border-strong);background:#fff;color:var(--qq-ink);border-radius:10px;padding:8px 14px;font-size:13px;font-family:inherit;cursor:pointer;transition:all .15s}.btn-ghost[data-v-3dd8affe]:hover{border-color:var(--qq-primary);color:var(--qq-primary);background:var(--qq-soft)}.btn-ghost[data-v-3dd8affe]:disabled{opacity:.5;cursor:default}.chip[data-v-3dd8affe]{display:inline-flex;align-items:center;font-size:11px;padding:3px 9px;border-radius:999px;background:var(--qq-chip-soft);color:var(--qq-ink);border:1px solid #C9DFF5;white-space:nowrap}.chip-ok[data-v-3dd8affe]{background:#e6f6ee;color:#1f7a52;border-color:#bfe6d3}.chip-soft[data-v-3dd8affe]{background:var(--qq-chip-soft)}.chip-mute[data-v-3dd8affe]{background:#f2f5f9;color:var(--qq-sub);border-color:#e0e8f2}.mini[data-v-3dd8affe]{border:1px dashed var(--qq-border-strong);background:transparent;color:var(--qq-sub);border-radius:7px;padding:3px 9px;font-size:11px;font-family:inherit;cursor:pointer;white-space:nowrap}.mini[data-v-3dd8affe]:hover{color:var(--qq-primary);border-color:var(--qq-primary);background:var(--qq-soft)}.link-btn[data-v-3dd8affe]{border:none;background:none;font-size:12px;color:var(--qq-primary);cursor:pointer;font-family:inherit}.link-btn.danger[data-v-3dd8affe]{color:var(--qq-err)}.link-btn[data-v-3dd8affe]:hover{text-decoration:underline}.srv[data-v-3dd8affe]{border:1px solid var(--qq-border);border-radius:14px;padding:16px;margin-top:12px;background:linear-gradient(180deg,#fff,#f8fbff)}.srv-head[data-v-3dd8affe]{display:flex;flex-wrap:wrap;align-items:center;gap:10px}.srv-sub[data-v-3dd8affe]{margin-top:14px;padding-top:14px;border-top:1px dashed var(--qq-border)}.row[data-v-3dd8affe]{display:flex;flex-wrap:wrap;align-items:center;gap:8px;margin-top:10px}.arrow[data-v-3dd8affe]{color:var(--qq-sub)}.empty[data-v-3dd8affe]{font-size:12px;color:var(--qq-sub);padding:18px;border:1px dashed var(--qq-border);border-radius:12px;margin-top:12px;text-align:center}.recent-row[data-v-3dd8affe]{display:flex;flex-wrap:wrap;align-items:center;gap:10px;padding:10px 2px;border-bottom:1px dashed #E3F1FF}.recent-row[data-v-3dd8affe]:last-child{border-bottom:none}.recent-name[data-v-3dd8affe]{font-size:12px;color:var(--qq-sub)}.recent-id[data-v-3dd8affe]{font-size:12px;font-family:ui-monospace,Consolas,monospace;color:var(--qq-ink);word-break:break-all}.recent-time[data-v-3dd8affe]{font-size:11px;color:#a9bfd4;margin-left:auto}.log-box[data-v-3dd8affe]{margin-top:12px;max-height:300px;overflow:auto;background:var(--qq-ink);border-radius:12px;padding:14px 16px}.log-empty[data-v-3dd8affe]{font-size:12px;color:#7e97b0}.log-line[data-v-3dd8affe]{display:flex;gap:10px;font-family:ui-monospace,Consolas,monospace;font-size:12px;line-height:1.8;color:#e3f1ff}.log-time[data-v-3dd8affe]{color:#7e97b0;flex-shrink:0}.log-msg[data-v-3dd8affe]{word-break:break-all}.lv-warn .log-msg[data-v-3dd8affe]{color:var(--qq-accent)}.lv-error .log-msg[data-v-3dd8affe]{color:#ffb3b1}.lv-debug .log-msg[data-v-3dd8affe]{color:#a9bfd4}.foot[data-v-3dd8affe]{text-align:center;font-size:11px;color:#a9bfd4}.qq-theme[data-v-3dd8affe]{color-scheme:light!important;background-color:#f7fbff!important;color:#14304d!important}.qq-theme .card[data-v-3dd8affe]{background-color:#fff!important;border-color:#c9dff5!important}.qq-theme .hero[data-v-3dd8affe]{border-color:#c6e4ff!important}.qq-theme .hero-title[data-v-3dd8affe],.qq-theme .card-head h2[data-v-3dd8affe],.qq-theme .field-label[data-v-3dd8affe],.qq-theme .check[data-v-3dd8affe],.qq-theme .recent-id[data-v-3dd8affe]{color:#14304d!important}.qq-theme .hero-meta[data-v-3dd8affe],.qq-theme .stat-label[data-v-3dd8affe],.qq-theme .hint[data-v-3dd8affe],.qq-theme .recent-name[data-v-3dd8affe],.qq-theme .empty[data-v-3dd8affe],.qq-theme .field>span[data-v-3dd8affe]{color:#5f7c99!important}.qq-theme .stat[data-v-3dd8affe]{background-color:#f2f8ff!important;border-color:#e3f1ff!important}.qq-theme .stat-num[data-v-3dd8affe]{color:#2a6fd6!important}.qq-theme .input[data-v-3dd8affe],.qq-theme .btn-ghost[data-v-3dd8affe]{background-color:#fff!important;color:#14304d!important}.qq-theme .chip[data-v-3dd8affe]{background-color:#e3f1ff!important;color:#14304d!important;border-color:#c9dff5!important}.qq-theme .chip-ok[data-v-3dd8affe]{background-color:#e6f6ee!important;color:#1f7a52!important}.qq-theme .chip-mute[data-v-3dd8affe]{background-color:#f2f5f9!important;color:#5f7c99!important}.qq-theme .note[data-v-3dd8affe]{background-color:#ffefb0!important;color:#7a5b00!important}.qq-theme .srv[data-v-3dd8affe]{background:#fff!important;border-color:#c9dff5!important}.qq-theme .log-box[data-v-3dd8affe]{background-color:#14304d!important}.qq-theme .log-line[data-v-3dd8affe]{color:#e3f1ff!important}.qq-theme .btn-primary[data-v-3dd8affe]{color:#fff!important;background-color:#2a6fd6!important}.ml-auto[data-v-3dd8affe]{margin-left:auto}.mt-3[data-v-3dd8affe]{margin-top:.75rem}.mt-4[data-v-3dd8affe]{margin-top:1rem}.h-24[data-v-3dd8affe]{height:6rem}.w-40[data-v-3dd8affe]{width:10rem}.w-42[data-v-3dd8affe]{width:10.5rem}.w-48[data-v-3dd8affe]{width:12rem}.grow[data-v-3dd8affe]{flex-grow:1}')),document.head.appendChild(a)}}catch(d){console.error("vite-plugin-css-injected-by-js",d)}})();
function ie(m) {
  return m && m.__esModule && Object.prototype.hasOwnProperty.call(m, "default") ? m.default : m;
}
var I, J;
function ue() {
  return J || (J = 1, I = Vue), I;
}
var e = ue(), P, _;
function me() {
  return _ || (_ = 1, P = TDesign), P;
}
var r = me(), O, z;
function pe() {
  return z || (z = 1, O = mslxRequest), O;
}
var ve = pe();
const Ve = /* @__PURE__ */ ie(ve), C = "/api/plugin/mslx-plugin-kajiuli-qqbot/qq", W = 1 << 25, X = 1 << 30, H = 4096, Ne = /* @__PURE__ */ e.defineComponent({
  __name: "QqPage",
  setup(m) {
    const f = e.ref(!0), u = e.ref(""), p = e.ref(!1), d = e.ref(""), c = e.ref({ qq: {}, stats: {}, servers: [] }), o = e.ref(null), b = e.ref([]), y = e.ref([]), N = e.ref([]), E = e.ref(""), h = e.ref(""), D = e.ref(""), T = e.ref(0), x = e.ref(null);
    let S = null;
    const $ = e.computed(() => c.value?.qq?.status === "online"), F = e.computed(() => {
      const l = c.value?.qq?.status;
      return l === "online" ? c.value?.qq?.selfName ? `已上线：${c.value.qq.selfName}` : "已上线" : l === "connecting" ? "正在连接…" : l === "error" ? "连接失败" : "未连接";
    });
    function Y() {
      return { open: !0, close: !0, restart: !1, offline: !1, recover: !1, join: !1, quit: !1, death: !1, count: !1 };
    }
    function K() {
      const l = window, n = l.mslxRequest || l.MSLX_API || l.mslxApi || Ve;
      return n && typeof n.get == "function" ? n : null;
    }
    const Q = e.ref("");
    function Z(l) {
      if (!l || typeof l != "object") return l;
      if (l.data !== void 0 && (l.status !== void 0 || l.config !== void 0) && (l = l.data), l && typeof l == "object" && l.code !== void 0) {
        if (l.code !== 200) throw new Error(l.message || "请求失败");
        return l.data;
      }
      return l;
    }
    async function i(l, n = {}) {
      const t = (n.method || "GET").toUpperCase(), s = n.body ? JSON.parse(n.body) : void 0, a = K();
      Q.value = a ? "宿主 mslxRequest" : "浏览器 fetch（未拿到宿主请求实例）";
      let U;
      if (a) {
        const k = { requestToSlaveNode: !1, withToken: !0 };
        U = t === "GET" ? await a.get({ url: C + l }, k) : await a.post({ url: C + l, data: s }, k);
      } else {
        const k = localStorage.getItem("mslx-web-token") || "", w = await fetch(C + l, {
          method: t,
          credentials: "include",
          headers: {
            "Content-Type": "application/json",
            ...k ? { "x-user-token": k } : {}
          },
          body: s ? JSON.stringify(s) : void 0
        });
        if (!w.ok) throw new Error(`请求失败 HTTP ${w.status}${w.status === 401 ? "（认证凭证没带上）" : ""}`);
        U = await w.json();
      }
      return Z(U);
    }
    async function R() {
      u.value = "", f.value = !0;
      try {
        const [l, n, t] = await Promise.all([i("/status"), i("/config"), i("/instances")]);
        c.value = l, o.value = n.config, b.value = t, h.value = (n.config.qq.ownerOpenIds || []).join(`
`), o.value.servers || (o.value.servers = []), await Promise.all([B(), j()]);
      } catch (l) {
        u.value = l?.message || String(l), r.MessagePlugin.error(u.value);
      } finally {
        f.value = !1;
      }
    }
    async function g() {
      try {
        c.value = await i("/status");
      } catch {
      }
    }
    async function B() {
      try {
        y.value = await i("/recent");
      } catch {
      }
    }
    async function j() {
      try {
        const l = await i("/logs?count=200&after=" + T.value);
        l && l.length && (N.value = N.value.concat(l).slice(-200), T.value = l[l.length - 1].seq);
      } catch {
      }
    }
    function q(l) {
      return ((o.value?.qq.intents || 0) & l) !== 0;
    }
    function M(l) {
      o.value && (o.value.qq.intents = q(l) ? o.value.qq.intents & ~l : o.value.qq.intents | l);
    }
    async function ee() {
      if (o.value) {
        p.value = !0;
        try {
          o.value.qq.ownerOpenIds = h.value.split(/[\s,，;；]+/).map((l) => l.trim()).filter((l) => l.length > 0), await i("/config", {
            method: "POST",
            body: JSON.stringify({
              config: o.value,
              appSecret: E.value || void 0,
              restartGateway: !0
            })
          }), E.value = "", r.MessagePlugin.success("已保存，正在按新配置连接"), setTimeout(g, 1500);
        } catch (l) {
          r.MessagePlugin.error(l.message);
        } finally {
          p.value = !1;
        }
      }
    }
    async function te() {
      d.value = "reload";
      try {
        const l = await i("/config/reload", { method: "POST" });
        o.value = l.config, h.value = (l.config.qq.ownerOpenIds || []).join(`
`), E.value = "", r.MessagePlugin.success(l.source === "panel" ? "已读取 MSLX 插件配置并重连" : "面板里还没有配置，读的是数据目录里的副本"), setTimeout(g, 1200);
      } catch (l) {
        r.MessagePlugin.error(l.message);
      } finally {
        d.value = "";
      }
    }
    async function le() {
      d.value = "reconnect";
      try {
        await i("/gateway/restart", { method: "POST" }), r.MessagePlugin.success("已发起重连，看下面的日志"), setTimeout(g, 1500);
      } catch (l) {
        r.MessagePlugin.error(l.message);
      } finally {
        d.value = "";
      }
    }
    async function ae() {
      d.value = "stop";
      try {
        await i("/gateway/stop", { method: "POST" }), r.MessagePlugin.success("已断开"), setTimeout(g, 500);
      } catch (l) {
        r.MessagePlugin.error(l.message);
      } finally {
        d.value = "";
      }
    }
    async function L(l) {
      d.value = "test";
      try {
        const n = await i("/test", {
          method: "POST",
          body: JSON.stringify({
            groupOpenId: l?.groupOpenId || "",
            channelId: l?.channelId || "",
            text: D.value || void 0
          })
        });
        r.MessagePlugin.success(`已发送，去${n.group ? " 群" : ""}${n.channel ? " 频道" : ""}里看看`);
      } catch (n) {
        r.MessagePlugin.error(n.message);
      } finally {
        d.value = "";
      }
    }
    function ne() {
      if (!o.value) return;
      const l = new Set(o.value.servers.map((t) => t.instanceId)), n = b.value.find((t) => !l.has(t.id)) || b.value[0];
      o.value.servers.push({
        instanceId: n ? n.id : 1,
        name: n ? n.name : "",
        groupOpenId: "",
        channelId: "",
        syncCode: "",
        chatBridge: !0,
        allowCmd: !0,
        offlineMinutes: 10,
        restartWindow: 300,
        events: Y()
      });
    }
    function oe(l) {
      o.value?.servers.splice(l, 1);
    }
    function ce() {
      o.value?.qq.customCommands.push({ name: "", cmd: "" });
    }
    function A(l, n) {
      const t = y.value.find((s) => s.kind === l);
      if (!t) {
        r.MessagePlugin.warning(l === "group" ? "还没收到过群消息，先把机器人拉进群并 @ 它一下" : "还没收到过频道消息");
        return;
      }
      l === "group" ? n.groupOpenId = t.id : n.channelId = t.id, r.MessagePlugin.success("填好了");
    }
    function se(l) {
      navigator.clipboard?.writeText(l).then(
        () => r.MessagePlugin.success("已复制"),
        () => r.MessagePlugin.warning("复制失败，手动选中吧")
      );
    }
    function re(l) {
      if (!l) return "-";
      const n = new Date(l), t = (s) => String(s).padStart(2, "0");
      return `${t(n.getMonth() + 1)}-${t(n.getDate())} ${t(n.getHours())}:${t(n.getMinutes())}:${t(n.getSeconds())}`;
    }
    function de(l) {
      return l === "group" ? "群聊" : l === "c2c" ? "单聊" : "频道";
    }
    let v = null, V = null, G = "";
    return e.onMounted(async () => {
      G = document.documentElement.style.colorScheme, document.documentElement.style.colorScheme = "light", v = document.createElement("meta"), v.name = "color-scheme", v.content = "light", document.head.appendChild(v), V = document.createElement("style"), V.id = "qq-theme-lock", V.textContent = "html,body{background:#F7FBFF !important;color:#14304D !important;}body>#app,body>#root,.mslx-layout,.mslx-container,.el-main,.el-container{background:#F7FBFF !important;color:#14304D !important;}", document.head.appendChild(V), await R(), S = setInterval(async () => {
        await g(), await j(), await B();
      }, 4e3);
    }), e.onUnmounted(() => {
      S && clearInterval(S), v?.remove(), v = null, V?.remove(), V = null, document.documentElement.style.colorScheme = G;
    }), (l, n) => (e.openBlock(), e.createElementBlock("div", { class: "qq-theme" }, [
      e.createElementVNode("section", { class: "card hero" }, [
        e.createElementVNode("div", { class: "hero-top" }, [
          e.createElementVNode("span", {
            class: e.normalizeClass(["dot", $.value ? "dot-ok" : F.value === "连接失败" ? "dot-err" : "dot-idle"])
          }, null, 2),
          e.createElementVNode("h1", { class: "hero-title" }, "QQ 官方机器人"),
          e.createElementVNode("span", {
            class: e.normalizeClass(["chip", $.value ? "chip-ok" : "chip-mute"])
          }, e.toDisplayString(F.value), 3),
          c.value.qq?.appId ? (e.openBlock(), e.createElementBlock("span", {
            key: 0,
            class: "hero-meta"
          }, "AppID " + e.toDisplayString(c.value.qq.appId), 1)) : e.createCommentVNode("", !0),
          e.createElementVNode("div", { class: "hero-actions" }, [
            e.createElementVNode("button", {
              class: "btn-ghost",
              disabled: d.value === "reconnect",
              onClick: le
            }, "重连", 8, ["disabled"]),
            e.createElementVNode("button", {
              class: "btn-ghost",
              disabled: d.value === "stop",
              onClick: ae
            }, "断开", 8, ["disabled"])
          ])
        ]),
        c.value.qq?.error ? (e.openBlock(), e.createElementBlock("p", {
          key: 0,
          class: "err-text"
        }, e.toDisplayString(c.value.qq.error), 1)) : e.createCommentVNode("", !0),
        e.createElementVNode("div", { class: "stat-grid" }, [
          e.createElementVNode("div", { class: "stat" }, [
            e.createElementVNode("div", { class: "stat-num" }, e.toDisplayString(c.value.stats?.msgsIn ?? 0), 1),
            e.createElementVNode("div", { class: "stat-label" }, "收到消息")
          ]),
          e.createElementVNode("div", { class: "stat" }, [
            e.createElementVNode("div", { class: "stat-num" }, e.toDisplayString(c.value.stats?.msgsOut ?? 0), 1),
            e.createElementVNode("div", { class: "stat-label" }, "发出消息")
          ]),
          e.createElementVNode("div", { class: "stat" }, [
            e.createElementVNode("div", { class: "stat-num" }, e.toDisplayString(c.value.stats?.cmds ?? 0), 1),
            e.createElementVNode("div", { class: "stat-label" }, "执行命令")
          ]),
          e.createElementVNode("div", { class: "stat" }, [
            e.createElementVNode("div", { class: "stat-num" }, e.toDisplayString(c.value.servers?.length ?? 0), 1),
            e.createElementVNode("div", { class: "stat-label" }, "接入实例")
          ]),
          e.createElementVNode("div", { class: "stat" }, [
            e.createElementVNode("div", { class: "stat-num" }, e.toDisplayString(c.value.stats?.bindings ?? 0), 1),
            e.createElementVNode("div", { class: "stat-label" }, "已绑定玩家")
          ])
        ])
      ]),
      o.value ? e.createCommentVNode("", !0) : (e.openBlock(), e.createElementBlock("section", {
        key: 0,
        class: "card"
      }, [
        e.createElementVNode("div", { class: "empty" }, [
          u.value ? (e.openBlock(), e.createElementBlock(e.Fragment, { key: 1 }, [
            e.createElementVNode("b", null, "读取失败："),
            e.createTextVNode(e.toDisplayString(u.value), 1)
          ], 64)) : (e.openBlock(), e.createElementBlock(e.Fragment, { key: 0 }, [
            e.createTextVNode("正在读取插件配置…")
          ], 64))
        ]),
        u.value ? (e.openBlock(), e.createElementBlock("p", {
          key: 0,
          class: "hint"
        }, "请求方式：" + e.toDisplayString(Q.value) + "　接口：" + e.toDisplayString(C) + "/config", 1)) : e.createCommentVNode("", !0),
        u.value ? (e.openBlock(), e.createElementBlock("div", {
          key: 1,
          class: "actions-row"
        }, [
          e.createElementVNode("button", {
            class: "btn-primary",
            onClick: R
          }, "重试")
        ])) : e.createCommentVNode("", !0)
      ])),
      o.value ? (e.openBlock(), e.createElementBlock(e.Fragment, { key: 1 }, [
        e.createElementVNode("section", { class: "card" }, [
          e.createElementVNode("div", { class: "card-head" }, [
            e.createElementVNode("i", { class: "bar" }),
            e.createElementVNode("h2", null, "连接")
          ]),
          e.createElementVNode("p", { class: "hint" }, [
            e.createTextVNode(" 去 "),
            e.createElementVNode("a", {
              href: "https://q.qq.com",
              target: "_blank",
              class: "link"
            }, "q.qq.com"),
            e.createTextVNode(" 建一个机器人，把「开发设置」里的 AppID 和 AppSecret 填进来。 插件走 WebSocket 长连接，不用公网 IP、也不用配回调地址；机器人上线后把它拉进群，@ 它发「帮助」就能用。 ")
          ]),
          e.createElementVNode("p", { class: "hint" }, [
            e.createTextVNode(" 这里改的就是 "),
            e.createElementVNode("b", null, "MSLX 插件管理里那份插件配置"),
            e.createTextVNode("：在插件管理点「配置」直接改 JSON 也行，改完回来点「从面板重新读取」。 当前来源：" + e.toDisplayString(c.value.configSource === "panel" ? "MSLX 插件配置" : "数据目录副本") + "。 ", 1)
          ]),
          e.createElementVNode("div", { class: "grid-2" }, [
            e.createElementVNode("label", { class: "field" }, [
              e.createElementVNode("span", null, "AppID"),
              e.withDirectives(e.createElementVNode("input", {
                "onUpdate:modelValue": n[0] || (n[0] = (t) => o.value.qq.appId = t),
                class: "input",
                placeholder: "1020xxxxxx"
              }, null, 512), [
                [e.vModelText, o.value.qq.appId]
              ])
            ]),
            e.createElementVNode("label", { class: "field" }, [
              e.createElementVNode("span", null, "AppSecret"),
              e.withDirectives(e.createElementVNode("input", {
                "onUpdate:modelValue": n[1] || (n[1] = (t) => E.value = t),
                class: "input",
                placeholder: o.value?.qq?.appSecret ? `已配置 ${o.value.qq.appSecret}` : "填机器人的 AppSecret"
              }, null, 8, ["placeholder"]), [
                [e.vModelText, E.value]
              ])
            ])
          ]),
          e.createElementVNode("label", { class: "field mt-4" }, [
            e.createElementVNode("span", null, "服主 openid（一行一个，留空则谁都能用管理命令）"),
            e.withDirectives(e.createElementVNode("textarea", {
              "onUpdate:modelValue": n[2] || (n[2] = (t) => h.value = t),
              class: "input mono h-24",
              placeholder: "先在群里 @ 机器人 发「我是谁」拿到自己的 openid，复制过来"
            }, null, 512), [
              [e.vModelText, h.value]
            ])
          ]),
          e.createElementVNode("div", { class: "mt-4" }, [
            e.createElementVNode("div", { class: "field-label" }, "订阅事件"),
            e.createElementVNode("div", { class: "check-list" }, [
              e.createElementVNode("label", { class: "check" }, [
                e.createElementVNode("input", {
                  type: "checkbox",
                  checked: q(W),
                  onChange: n[3] || (n[3] = (t) => M(W))
                }, null, 40, ["checked"]),
                e.createTextVNode(" 群聊 @我 与私聊（必选）")
              ]),
              e.createElementVNode("label", { class: "check" }, [
                e.createElementVNode("input", {
                  type: "checkbox",
                  checked: q(X),
                  onChange: n[4] || (n[4] = (t) => M(X))
                }, null, 40, ["checked"]),
                e.createTextVNode(" 频道里 @我（想在 QQ 频道用就勾上）")
              ]),
              e.createElementVNode("label", { class: "check" }, [
                e.createElementVNode("input", {
                  type: "checkbox",
                  checked: q(H),
                  onChange: n[5] || (n[5] = (t) => M(H))
                }, null, 40, ["checked"]),
                e.createTextVNode(" 频道私信（没开这个权限先别勾，否则会连不上）")
              ])
            ])
          ]),
          e.createElementVNode("div", { class: "actions-row" }, [
            e.createElementVNode("button", {
              class: "btn-primary",
              disabled: p.value,
              onClick: ee
            }, e.toDisplayString(p.value ? "保存中…" : "保存并连接"), 9, ["disabled"]),
            e.createElementVNode("button", {
              class: "btn-ghost",
              disabled: d.value === "reload",
              onClick: te
            }, "从面板重新读取", 8, ["disabled"]),
            e.createElementVNode("button", {
              class: "btn-ghost",
              disabled: d.value === "test",
              onClick: n[6] || (n[6] = (t) => L())
            }, "发条测试消息", 8, ["disabled"]),
            e.withDirectives(e.createElementVNode("input", {
              "onUpdate:modelValue": n[7] || (n[7] = (t) => D.value = t),
              class: "input grow",
              placeholder: "测试内容（留空发默认文案）"
            }, null, 512), [
              [e.vModelText, D.value]
            ])
          ])
        ]),
        e.createElementVNode("section", { class: "card" }, [
          e.createElementVNode("div", { class: "card-head" }, [
            e.createElementVNode("i", { class: "bar" }),
            e.createElementVNode("h2", null, "服务器"),
            e.createElementVNode("button", {
              class: "btn-ghost ml-auto",
              onClick: ne
            }, "添加实例")
          ]),
          e.createElementVNode("p", { class: "hint" }, " 一个群/频道只接一台服。不知道群 openid 的话，把机器人拉进群 @ 它一下，下面「最近会话」里就会出现； 也可以在群里直接发「绑定群 <服名>」。 "),
          o.value.servers.length ? e.createCommentVNode("", !0) : (e.openBlock(), e.createElementBlock("div", {
            key: 0,
            class: "empty"
          }, "还没有接入实例，点右上角「添加实例」")),
          (e.openBlock(!0), e.createElementBlock(e.Fragment, null, e.renderList(o.value.servers, (t, s) => (e.openBlock(), e.createElementBlock("div", {
            key: s,
            class: "srv"
          }, [
            e.createElementVNode("div", { class: "srv-head" }, [
              e.withDirectives(e.createElementVNode("select", {
                "onUpdate:modelValue": (a) => t.instanceId = a,
                class: "input w-48"
              }, [
                (e.openBlock(!0), e.createElementBlock(e.Fragment, null, e.renderList(b.value, (a) => (e.openBlock(), e.createElementBlock("option", {
                  key: a.id,
                  value: a.id
                }, e.toDisplayString(a.name) + "（#" + e.toDisplayString(a.id) + "）", 9, ["value"]))), 128))
              ], 8, ["onUpdate:modelValue"]), [
                [
                  e.vModelSelect,
                  t.instanceId,
                  void 0,
                  { number: !0 }
                ]
              ]),
              e.withDirectives(e.createElementVNode("input", {
                "onUpdate:modelValue": (a) => t.name = a,
                class: "input w-42",
                placeholder: "QQ 里显示的名字"
              }, null, 8, ["onUpdate:modelValue"]), [
                [e.vModelText, t.name]
              ]),
              e.createElementVNode("span", {
                class: e.normalizeClass(["chip", c.value.servers?.find((a) => a.instanceId === t.instanceId)?.running ? "chip-ok" : "chip-mute"])
              }, e.toDisplayString(c.value.servers?.find((a) => a.instanceId === t.instanceId)?.running ? "运行中" : "未运行"), 3),
              e.createElementVNode("button", {
                class: "link-btn danger ml-auto",
                onClick: (a) => oe(s)
              }, "移除", 8, ["onClick"])
            ]),
            e.createElementVNode("div", { class: "grid-2 mt-3" }, [
              e.createElementVNode("label", { class: "field" }, [
                e.createElementVNode("span", { class: "field-inline" }, [
                  e.createTextVNode("群 openid "),
                  e.createElementVNode("button", {
                    class: "mini",
                    onClick: (a) => A("group", t)
                  }, "用最近一个", 8, ["onClick"])
                ]),
                e.withDirectives(e.createElementVNode("input", {
                  "onUpdate:modelValue": (a) => t.groupOpenId = a,
                  class: "input mono",
                  placeholder: "群里 @ 机器人 一次就会出现在下面"
                }, null, 8, ["onUpdate:modelValue"]), [
                  [e.vModelText, t.groupOpenId]
                ])
              ]),
              e.createElementVNode("label", { class: "field" }, [
                e.createElementVNode("span", { class: "field-inline" }, [
                  e.createTextVNode("频道 ID "),
                  e.createElementVNode("button", {
                    class: "mini",
                    onClick: (a) => A("guild", t)
                  }, "用最近一个", 8, ["onClick"])
                ]),
                e.withDirectives(e.createElementVNode("input", {
                  "onUpdate:modelValue": (a) => t.channelId = a,
                  class: "input mono",
                  placeholder: "QQ 频道的频道 ID，可留空"
                }, null, 8, ["onUpdate:modelValue"]), [
                  [e.vModelText, t.channelId]
                ])
              ]),
              e.createElementVNode("label", { class: "field" }, [
                e.createElementVNode("span", null, "同步码（玩家在群里发「同步码」能看到）"),
                e.withDirectives(e.createElementVNode("input", {
                  "onUpdate:modelValue": (a) => t.syncCode = a,
                  class: "input mono",
                  placeholder: "比如 x7k2-9f1"
                }, null, 8, ["onUpdate:modelValue"]), [
                  [e.vModelText, t.syncCode]
                ])
              ]),
              e.createElementVNode("div", { class: "check-list center" }, [
                e.createElementVNode("label", { class: "check" }, [
                  e.withDirectives(e.createElementVNode("input", {
                    "onUpdate:modelValue": (a) => t.chatBridge = a,
                    type: "checkbox"
                  }, null, 8, ["onUpdate:modelValue"]), [
                    [e.vModelCheckbox, t.chatBridge]
                  ]),
                  e.createTextVNode(" 聊天互通（游戏 ↔ 群/频道）")
                ]),
                e.createElementVNode("label", { class: "check" }, [
                  e.withDirectives(e.createElementVNode("input", {
                    "onUpdate:modelValue": (a) => t.allowCmd = a,
                    type: "checkbox"
                  }, null, 8, ["onUpdate:modelValue"]), [
                    [e.vModelCheckbox, t.allowCmd]
                  ]),
                  e.createTextVNode(" 允许在 QQ 里执行命令")
                ])
              ])
            ]),
            e.createElementVNode("div", { class: "actions-row" }, [
              e.createElementVNode("button", {
                class: "mini",
                onClick: (a) => x.value = x.value === s ? null : s
              }, e.toDisplayString(x.value === s ? "收起播报设置" : "播报设置"), 9, ["onClick"]),
              e.createElementVNode("button", {
                class: "mini",
                onClick: (a) => L(t)
              }, "往这里发测试", 8, ["onClick"])
            ]),
            x.value === s ? (e.openBlock(), e.createElementBlock("div", {
              key: 0,
              class: "srv-sub"
            }, [
              e.createElementVNode("div", { class: "field-label" }, "播报哪些事件"),
              e.createElementVNode("div", { class: "check-grid" }, [
                e.createElementVNode("label", { class: "check" }, [
                  e.withDirectives(e.createElementVNode("input", {
                    "onUpdate:modelValue": (a) => t.events.open = a,
                    type: "checkbox"
                  }, null, 8, ["onUpdate:modelValue"]), [
                    [e.vModelCheckbox, t.events.open]
                  ]),
                  e.createTextVNode(" 开服")
                ]),
                e.createElementVNode("label", { class: "check" }, [
                  e.withDirectives(e.createElementVNode("input", {
                    "onUpdate:modelValue": (a) => t.events.close = a,
                    type: "checkbox"
                  }, null, 8, ["onUpdate:modelValue"]), [
                    [e.vModelCheckbox, t.events.close]
                  ]),
                  e.createTextVNode(" 停服")
                ]),
                e.createElementVNode("label", { class: "check" }, [
                  e.withDirectives(e.createElementVNode("input", {
                    "onUpdate:modelValue": (a) => t.events.restart = a,
                    type: "checkbox"
                  }, null, 8, ["onUpdate:modelValue"]), [
                    [e.vModelCheckbox, t.events.restart]
                  ]),
                  e.createTextVNode(" 重启")
                ]),
                e.createElementVNode("label", { class: "check" }, [
                  e.withDirectives(e.createElementVNode("input", {
                    "onUpdate:modelValue": (a) => t.events.offline = a,
                    type: "checkbox"
                  }, null, 8, ["onUpdate:modelValue"]), [
                    [e.vModelCheckbox, t.events.offline]
                  ]),
                  e.createTextVNode(" 离线告警")
                ]),
                e.createElementVNode("label", { class: "check" }, [
                  e.withDirectives(e.createElementVNode("input", {
                    "onUpdate:modelValue": (a) => t.events.recover = a,
                    type: "checkbox"
                  }, null, 8, ["onUpdate:modelValue"]), [
                    [e.vModelCheckbox, t.events.recover]
                  ]),
                  e.createTextVNode(" 崩溃自动恢复")
                ]),
                e.createElementVNode("label", { class: "check" }, [
                  e.withDirectives(e.createElementVNode("input", {
                    "onUpdate:modelValue": (a) => t.events.join = a,
                    type: "checkbox"
                  }, null, 8, ["onUpdate:modelValue"]), [
                    [e.vModelCheckbox, t.events.join]
                  ]),
                  e.createTextVNode(" 玩家进入")
                ]),
                e.createElementVNode("label", { class: "check" }, [
                  e.withDirectives(e.createElementVNode("input", {
                    "onUpdate:modelValue": (a) => t.events.quit = a,
                    type: "checkbox"
                  }, null, 8, ["onUpdate:modelValue"]), [
                    [e.vModelCheckbox, t.events.quit]
                  ]),
                  e.createTextVNode(" 玩家离开")
                ]),
                e.createElementVNode("label", { class: "check" }, [
                  e.withDirectives(e.createElementVNode("input", {
                    "onUpdate:modelValue": (a) => t.events.death = a,
                    type: "checkbox"
                  }, null, 8, ["onUpdate:modelValue"]), [
                    [e.vModelCheckbox, t.events.death]
                  ]),
                  e.createTextVNode(" 死亡信息")
                ]),
                e.createElementVNode("label", { class: "check" }, [
                  e.withDirectives(e.createElementVNode("input", {
                    "onUpdate:modelValue": (a) => t.events.count = a,
                    type: "checkbox"
                  }, null, 8, ["onUpdate:modelValue"]), [
                    [e.vModelCheckbox, t.events.count]
                  ]),
                  e.createTextVNode(" 人数变化")
                ])
              ]),
              e.createElementVNode("div", { class: "grid-2 mt-3" }, [
                e.createElementVNode("label", { class: "field" }, [
                  e.createElementVNode("span", null, "离线多少分钟后告警"),
                  e.withDirectives(e.createElementVNode("input", {
                    "onUpdate:modelValue": (a) => t.offlineMinutes = a,
                    type: "number",
                    min: "1",
                    class: "input"
                  }, null, 8, ["onUpdate:modelValue"]), [
                    [
                      e.vModelText,
                      t.offlineMinutes,
                      void 0,
                      { number: !0 }
                    ]
                  ])
                ]),
                e.createElementVNode("label", { class: "field" }, [
                  e.createElementVNode("span", null, "多少秒内重连算「重启」"),
                  e.withDirectives(e.createElementVNode("input", {
                    "onUpdate:modelValue": (a) => t.restartWindow = a,
                    type: "number",
                    min: "30",
                    class: "input"
                  }, null, 8, ["onUpdate:modelValue"]), [
                    [
                      e.vModelText,
                      t.restartWindow,
                      void 0,
                      { number: !0 }
                    ]
                  ])
                ])
              ]),
              e.createElementVNode("p", { class: "note" }, "群主动消息每月只有 4 条，长期播报建议填一个频道 ID；频道额度稳定得多。")
            ])) : e.createCommentVNode("", !0)
          ]))), 128))
        ]),
        e.createElementVNode("section", { class: "card" }, [
          e.createElementVNode("div", { class: "card-head" }, [
            e.createElementVNode("i", { class: "bar" }),
            e.createElementVNode("h2", null, "自定义命令"),
            e.createElementVNode("button", {
              class: "btn-ghost ml-auto",
              onClick: ce
            }, "加一条")
          ]),
          e.createElementVNode("p", { class: "hint" }, "左边是群里发的词，右边是实际下发的原版命令（不带 /）。"),
          (e.openBlock(!0), e.createElementBlock(e.Fragment, null, e.renderList(o.value.qq.customCommands, (t, s) => (e.openBlock(), e.createElementBlock("div", {
            key: s,
            class: "row"
          }, [
            e.withDirectives(e.createElementVNode("input", {
              "onUpdate:modelValue": (a) => t.name = a,
              class: "input w-40",
              placeholder: "白天"
            }, null, 8, ["onUpdate:modelValue"]), [
              [e.vModelText, t.name]
            ]),
            e.createElementVNode("span", { class: "arrow" }, "→"),
            e.withDirectives(e.createElementVNode("input", {
              "onUpdate:modelValue": (a) => t.cmd = a,
              class: "input grow mono",
              placeholder: "time set day"
            }, null, 8, ["onUpdate:modelValue"]), [
              [e.vModelText, t.cmd]
            ]),
            e.createElementVNode("button", {
              class: "mini",
              onClick: (a) => o.value.qq.customCommands.splice(s, 1)
            }, "删除", 8, ["onClick"])
          ]))), 128)),
          e.createElementVNode("label", { class: "check mt-3" }, [
            e.withDirectives(e.createElementVNode("input", {
              "onUpdate:modelValue": n[8] || (n[8] = (t) => o.value.qq.customOwnerOnly = t),
              type: "checkbox"
            }, null, 512), [
              [e.vModelCheckbox, o.value.qq.customOwnerOnly]
            ]),
            e.createTextVNode(" 只有服主能用自定义命令")
          ])
        ]),
        e.createElementVNode("section", { class: "card" }, [
          e.createElementVNode("div", { class: "card-head" }, [
            e.createElementVNode("i", { class: "bar" }),
            e.createElementVNode("h2", null, "最近会话"),
            e.createElementVNode("button", {
              class: "btn-ghost ml-auto",
              onClick: B
            }, "刷新")
          ]),
          e.createElementVNode("p", { class: "hint" }, "机器人收到过消息的群、单聊、频道。填配置时直接复制这里的 ID。"),
          y.value.length ? e.createCommentVNode("", !0) : (e.openBlock(), e.createElementBlock("div", {
            key: 0,
            class: "empty"
          }, "还没收到消息。把机器人拉进群，@ 它发一句「帮助」。")),
          (e.openBlock(!0), e.createElementBlock(e.Fragment, null, e.renderList(y.value, (t) => (e.openBlock(), e.createElementBlock("div", {
            key: t.kind + t.id,
            class: "recent-row"
          }, [
            e.createElementVNode("span", { class: "chip chip-soft" }, e.toDisplayString(de(t.kind)), 1),
            e.createElementVNode("span", { class: "recent-name" }, e.toDisplayString(t.name || "未命名"), 1),
            e.createElementVNode("code", { class: "recent-id" }, e.toDisplayString(t.id), 1),
            e.createElementVNode("span", { class: "recent-time" }, e.toDisplayString(re(t.at)) + " · " + e.toDisplayString(t.hits) + " 次", 1),
            e.createElementVNode("button", {
              class: "mini",
              onClick: (s) => se(t.id)
            }, "复制", 8, ["onClick"])
          ]))), 128))
        ]),
        e.createElementVNode("section", { class: "card" }, [
          e.createElementVNode("div", { class: "card-head" }, [
            e.createElementVNode("i", { class: "bar" }),
            e.createElementVNode("h2", null, "运行日志"),
            e.createElementVNode("button", {
              class: "btn-ghost ml-auto",
              onClick: n[9] || (n[9] = (t) => {
                N.value = [], T.value = 0;
              })
            }, "清屏")
          ]),
          e.createElementVNode("div", { class: "log-box" }, [
            N.value.length ? e.createCommentVNode("", !0) : (e.openBlock(), e.createElementBlock("div", {
              key: 0,
              class: "log-empty"
            }, "暂无日志")),
            (e.openBlock(!0), e.createElementBlock(e.Fragment, null, e.renderList(N.value, (t) => (e.openBlock(), e.createElementBlock("div", {
              key: t.seq,
              class: e.normalizeClass(["log-line", "lv-" + t.level])
            }, [
              e.createElementVNode("span", { class: "log-time" }, e.toDisplayString(t.clock), 1),
              e.createElementVNode("span", { class: "log-msg" }, e.toDisplayString(t.message), 1)
            ], 2))), 128))
          ])
        ])
      ], 64)) : e.createCommentVNode("", !0),
      e.createElementVNode("div", { class: "foot" }, "数据保存在 " + e.toDisplayString(c.value.dataPath || "插件数据目录"), 1)
    ]));
  }
}), Ee = (m, f) => {
  const u = m.__vccOpts || m;
  for (const [p, d] of f)
    u[p] = d;
  return u;
}, he = /* @__PURE__ */ Ee(Ne, [["__scopeId", "data-v-3dd8affe"]]), ge = {
  name: "mslx-plugin-kajiuli-qqbot",
  version: "1.4.2",
  routes: [
    {
      path: "/plugin-qq-bot",
      name: "PluginQqBotBase",
      component: "HOST_LAYOUT",
      meta: { title: "QQ 机器人", icon: "chat", roleCode: ["admin", "user"] },
      children: [
        {
          path: "",
          name: "PluginQqBot",
          component: he,
          meta: { title: "QQ 机器人", hidden: !0, roleCode: ["admin", "user"] }
        }
      ]
    }
  ]
};
export {
  ge as pluginConfig
};
