(function(){"use strict";try{if(typeof document<"u"){var a=document.createElement("style");a.appendChild(document.createTextNode('@unocss;.qq-theme[data-v-68b2b239]{--qq-bg: #F7FBFF;--qq-card: #FFFFFF;--qq-primary: #2A6FD6;--qq-primary-dark: #1F5CB8;--qq-ink: #14304D;--qq-sub: #5F7C99;--qq-border: #C9DFF5;--qq-border-strong: #A9BFD4;--qq-soft: #F2F8FF;--qq-chip: #C6E4FF;--qq-chip-soft: #E3F1FF;--qq-accent: #FFEFB0;--qq-ok: #2BA471;--qq-err: #C0504D;position:relative;display:flex;flex-direction:column;gap:16px;padding:20px 20px 40px;border-radius:20px;background:radial-gradient(640px 320px at 100% 0%,#e3f1ff,#e3f1ff00 70%),radial-gradient(520px 260px at 0% 100%,#f2f8ff,#f2f8ff00 70%),var(--qq-bg);color:var(--qq-ink);font-family:Microsoft YaHei,微软雅黑,PingFang SC,system-ui,sans-serif;overflow:hidden}.qq-theme[data-v-68b2b239]:before{content:"";position:absolute;inset:0 0 auto;height:4px;background:var(--qq-primary)}.card[data-v-68b2b239]{position:relative;background:var(--qq-card);border:1px solid var(--qq-border);border-radius:16px;padding:20px;box-shadow:0 1px 2px #14304d0a}.hero[data-v-68b2b239]{border-color:var(--qq-chip);overflow:hidden}.hero[data-v-68b2b239]:after,.card[data-v-68b2b239]:after{content:"";position:absolute;right:-56px;bottom:-70px;width:180px;height:180px;border-radius:50%;background:radial-gradient(circle at 50% 50%,#2a6fd61f,#2a6fd60f 62%,#2a6fd600 72%);pointer-events:none}.hero[data-v-68b2b239]:before{content:"";position:absolute;left:-90px;top:-120px;width:320px;height:320px;border-radius:50%;background:radial-gradient(circle at 50% 50%,#c6e4ff8c,#c6e4ff38 58%,#c6e4ff00 70%);pointer-events:none}.stat[data-v-68b2b239]{position:relative;overflow:hidden}.stat[data-v-68b2b239]:after{content:"";position:absolute;right:-26px;bottom:-34px;width:86px;height:86px;border-radius:50%;background:radial-gradient(circle at 50% 50%,#2a6fd61a,#2a6fd600 70%);pointer-events:none}.hero-top[data-v-68b2b239]{display:flex;flex-wrap:wrap;align-items:center;gap:10px}.hero-title[data-v-68b2b239]{font-size:19px;font-weight:800;letter-spacing:.5px;margin:0}.hero-meta[data-v-68b2b239]{font-size:12px;color:var(--qq-sub)}.hero-actions[data-v-68b2b239]{display:flex;gap:8px;margin-left:auto}.dot[data-v-68b2b239]{width:9px;height:9px;border-radius:50%}.dot-ok[data-v-68b2b239]{background:var(--qq-ok);box-shadow:0 0 0 3px #2ba47129}.dot-err[data-v-68b2b239]{background:var(--qq-err);box-shadow:0 0 0 3px #c0504d29}.dot-idle[data-v-68b2b239]{background:var(--qq-border-strong)}.err-text[data-v-68b2b239]{margin:10px 0 0;font-size:12px;color:var(--qq-err);word-break:break-all;background:#c0504d0f;border-left:3px solid var(--qq-err);border-radius:6px;padding:8px 10px}.stat-grid[data-v-68b2b239]{display:grid;grid-template-columns:repeat(5,minmax(0,1fr));gap:10px;margin-top:16px}@media(max-width:860px){.stat-grid[data-v-68b2b239]{grid-template-columns:repeat(2,minmax(0,1fr))}}.stat[data-v-68b2b239]{background:var(--qq-soft);border-radius:12px;padding:12px 14px;border:1px solid #E3F1FF}.stat-num[data-v-68b2b239]{font-size:21px;font-weight:800;color:var(--qq-primary);line-height:1.2}.stat-label[data-v-68b2b239]{font-size:11px;color:var(--qq-sub);margin-top:3px}.card-head[data-v-68b2b239]{display:flex;align-items:center;gap:10px;margin-bottom:6px}.card-head h2[data-v-68b2b239]{font-size:16px;font-weight:800;margin:0}.bar[data-v-68b2b239]{width:4px;height:18px;border-radius:4px;background:var(--qq-primary);display:inline-block}.hint[data-v-68b2b239]{font-size:12px;line-height:1.8;color:var(--qq-sub);margin:4px 0 0}.note[data-v-68b2b239]{font-size:12px;line-height:1.7;color:#7a5b00;background:var(--qq-accent);border-radius:8px;padding:8px 10px;margin:12px 0 0}.link[data-v-68b2b239]{color:var(--qq-primary);text-decoration:none;font-weight:600}.link[data-v-68b2b239]:hover{text-decoration:underline}.field[data-v-68b2b239]{display:flex;flex-direction:column;gap:6px;font-size:13px}.field>span[data-v-68b2b239]{color:var(--qq-sub)}.field-inline[data-v-68b2b239]{display:flex;align-items:center;gap:8px}.field-label[data-v-68b2b239]{font-size:13px;font-weight:700;color:var(--qq-ink);margin:4px 0 8px}.grid-2[data-v-68b2b239]{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:14px;margin-top:12px}@media(max-width:780px){.grid-2[data-v-68b2b239]{grid-template-columns:1fr}}.input[data-v-68b2b239]{width:100%;border:1px solid var(--qq-border);background:#fff;color:var(--qq-ink);border-radius:10px;padding:9px 11px;font-size:13px;outline:none;font-family:inherit;transition:border-color .15s,box-shadow .15s}.input[data-v-68b2b239]::placeholder{color:#a9bfd4}.input[data-v-68b2b239]:focus{border-color:var(--qq-primary);box-shadow:0 0 0 3px #2a6fd61f}.mono[data-v-68b2b239]{font-family:ui-monospace,Consolas,monospace;font-size:12px}.grow[data-v-68b2b239]{flex:1;min-width:160px}.w-40[data-v-68b2b239]{width:160px}.w-42[data-v-68b2b239]{width:170px}.w-48[data-v-68b2b239]{width:200px}.h-24[data-v-68b2b239]{height:96px;resize:vertical}.check-list[data-v-68b2b239]{display:flex;flex-direction:column;gap:8px}.check-list.center[data-v-68b2b239]{justify-content:center}.check-grid[data-v-68b2b239]{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:8px}@media(max-width:780px){.check-grid[data-v-68b2b239]{grid-template-columns:repeat(2,minmax(0,1fr))}}.check[data-v-68b2b239]{display:inline-flex;align-items:center;gap:8px;font-size:13px;color:var(--qq-ink);cursor:pointer}.check input[data-v-68b2b239]{accent-color:var(--qq-primary);width:14px;height:14px}.actions-row[data-v-68b2b239]{display:flex;flex-wrap:wrap;align-items:center;gap:10px;margin-top:16px}.btn-primary[data-v-68b2b239]{border:none;border-radius:10px;padding:9px 18px;font-size:13px;font-weight:700;font-family:inherit;color:#fff;background:linear-gradient(180deg,#3A7EE4 0%,var(--qq-primary) 100%);box-shadow:0 2px 6px #2a6fd640;cursor:pointer}.btn-primary[data-v-68b2b239]:hover{background:linear-gradient(180deg,#2A6FD6 0%,var(--qq-primary-dark) 100%)}.btn-primary[data-v-68b2b239]:disabled{opacity:.55;cursor:default;box-shadow:none}.btn-ghost[data-v-68b2b239]{border:1px solid var(--qq-border-strong);background:#fff;color:var(--qq-ink);border-radius:10px;padding:8px 14px;font-size:13px;font-family:inherit;cursor:pointer;transition:all .15s}.btn-ghost[data-v-68b2b239]:hover{border-color:var(--qq-primary);color:var(--qq-primary);background:var(--qq-soft)}.btn-ghost[data-v-68b2b239]:disabled{opacity:.5;cursor:default}.chip[data-v-68b2b239]{display:inline-flex;align-items:center;font-size:11px;padding:3px 9px;border-radius:999px;background:var(--qq-chip-soft);color:var(--qq-ink);border:1px solid #C9DFF5;white-space:nowrap}.chip-ok[data-v-68b2b239]{background:#e6f6ee;color:#1f7a52;border-color:#bfe6d3}.chip-soft[data-v-68b2b239]{background:var(--qq-chip-soft)}.chip-mute[data-v-68b2b239]{background:#f2f5f9;color:var(--qq-sub);border-color:#e0e8f2}.mini[data-v-68b2b239]{border:1px dashed var(--qq-border-strong);background:transparent;color:var(--qq-sub);border-radius:7px;padding:3px 9px;font-size:11px;font-family:inherit;cursor:pointer;white-space:nowrap}.mini[data-v-68b2b239]:hover{color:var(--qq-primary);border-color:var(--qq-primary);background:var(--qq-soft)}.mini-save[data-v-68b2b239]{border:1px solid var(--qq-primary);background:var(--qq-primary);color:#fff;padding:4px 12px;font-size:12px}.mini-save[data-v-68b2b239]:hover{background:var(--qq-primary-dark, #1F5CB8);border-color:var(--qq-primary-dark, #1F5CB8);color:#fff}.mini-save[data-v-68b2b239]:disabled{opacity:.6;cursor:default}.link-btn[data-v-68b2b239]{border:none;background:none;font-size:12px;color:var(--qq-primary);cursor:pointer;font-family:inherit}.link-btn.danger[data-v-68b2b239]{color:var(--qq-err)}.link-btn[data-v-68b2b239]:hover{text-decoration:underline}.srv[data-v-68b2b239]{border:1px solid var(--qq-border);border-radius:14px;padding:16px;margin-top:12px;background:linear-gradient(180deg,#fff,#f8fbff)}.srv-head[data-v-68b2b239]{display:flex;flex-wrap:wrap;align-items:center;gap:10px}.srv-sub[data-v-68b2b239]{margin-top:14px;padding-top:14px;border-top:1px dashed var(--qq-border)}.row[data-v-68b2b239]{display:flex;flex-wrap:wrap;align-items:center;gap:8px;margin-top:10px}.arrow[data-v-68b2b239]{color:var(--qq-sub)}.empty[data-v-68b2b239]{font-size:12px;color:var(--qq-sub);padding:18px;border:1px dashed var(--qq-border);border-radius:12px;margin-top:12px;text-align:center}.recent-row[data-v-68b2b239]{display:flex;flex-wrap:wrap;align-items:center;gap:10px;padding:10px 2px;border-bottom:1px dashed #E3F1FF}.recent-row[data-v-68b2b239]:last-child{border-bottom:none}.recent-name[data-v-68b2b239]{font-size:12px;color:var(--qq-sub)}.recent-id[data-v-68b2b239]{font-size:12px;font-family:ui-monospace,Consolas,monospace;color:var(--qq-ink);word-break:break-all}.recent-time[data-v-68b2b239]{font-size:11px;color:#a9bfd4;margin-left:auto}.log-box[data-v-68b2b239]{margin-top:12px;max-height:300px;overflow:auto;background:var(--qq-ink);border-radius:12px;padding:14px 16px}.log-empty[data-v-68b2b239]{font-size:12px;color:#7e97b0}.log-line[data-v-68b2b239]{display:flex;gap:10px;font-family:ui-monospace,Consolas,monospace;font-size:12px;line-height:1.8;color:#e3f1ff}.log-time[data-v-68b2b239]{color:#7e97b0;flex-shrink:0}.log-msg[data-v-68b2b239]{word-break:break-all}.lv-warn .log-msg[data-v-68b2b239]{color:var(--qq-accent)}.lv-error .log-msg[data-v-68b2b239]{color:#ffb3b1}.lv-debug .log-msg[data-v-68b2b239]{color:#a9bfd4}.foot[data-v-68b2b239]{text-align:center;font-size:11px;color:#a9bfd4}.qq-theme[data-v-68b2b239]{color-scheme:light!important;background-color:#f7fbff!important;color:#14304d!important}.qq-theme .card[data-v-68b2b239]{background-color:#fff!important;border-color:#c9dff5!important}.qq-theme .hero[data-v-68b2b239]{border-color:#c6e4ff!important}.qq-theme .hero-title[data-v-68b2b239],.qq-theme .card-head h2[data-v-68b2b239],.qq-theme .field-label[data-v-68b2b239],.qq-theme .check[data-v-68b2b239],.qq-theme .recent-id[data-v-68b2b239]{color:#14304d!important}.qq-theme .hero-meta[data-v-68b2b239],.qq-theme .stat-label[data-v-68b2b239],.qq-theme .hint[data-v-68b2b239],.qq-theme .recent-name[data-v-68b2b239],.qq-theme .empty[data-v-68b2b239],.qq-theme .field>span[data-v-68b2b239]{color:#5f7c99!important}.qq-theme .stat[data-v-68b2b239]{background-color:#f2f8ff!important;border-color:#e3f1ff!important}.qq-theme .stat-num[data-v-68b2b239]{color:#2a6fd6!important}.qq-theme .input[data-v-68b2b239],.qq-theme .btn-ghost[data-v-68b2b239]{background-color:#fff!important;color:#14304d!important}.qq-theme .chip[data-v-68b2b239]{background-color:#e3f1ff!important;color:#14304d!important;border-color:#c9dff5!important}.qq-theme .chip-ok[data-v-68b2b239]{background-color:#e6f6ee!important;color:#1f7a52!important}.qq-theme .chip-mute[data-v-68b2b239]{background-color:#f2f5f9!important;color:#5f7c99!important}.qq-theme .note[data-v-68b2b239]{background-color:#ffefb0!important;color:#7a5b00!important}.qq-theme .srv[data-v-68b2b239]{background:#fff!important;border-color:#c9dff5!important}.qq-theme .log-box[data-v-68b2b239]{background-color:#14304d!important}.qq-theme .log-line[data-v-68b2b239]{color:#e3f1ff!important}.qq-theme .btn-primary[data-v-68b2b239]{color:#fff!important;background-color:#2a6fd6!important}.ml-auto[data-v-68b2b239]{margin-left:auto}.mt-3[data-v-68b2b239]{margin-top:.75rem}.mt-4[data-v-68b2b239]{margin-top:1rem}.h-24[data-v-68b2b239]{height:6rem}.w-40[data-v-68b2b239]{width:10rem}.w-42[data-v-68b2b239]{width:10.5rem}.w-48[data-v-68b2b239]{width:12rem}.grow[data-v-68b2b239]{flex-grow:1}')),document.head.appendChild(a)}}catch(r){console.error("vite-plugin-css-injected-by-js",r)}})();
function me(m) {
  return m && m.__esModule && Object.prototype.hasOwnProperty.call(m, "default") ? m.default : m;
}
var P, H;
function pe() {
  return H || (H = 1, P = Vue), P;
}
var e = pe(), O, _;
function ve() {
  return _ || (_ = 1, O = TDesign), O;
}
var r = ve(), $, z;
function Ve() {
  return z || (z = 1, $ = mslxRequest), $;
}
var Ne = Ve();
const ge = /* @__PURE__ */ me(Ne), S = "/api/plugin/mslx-plugin-kajiuli-qqbot/qq", W = 1 << 25, X = 1 << 30, K = 4096, Ee = /* @__PURE__ */ e.defineComponent({
  __name: "QqPage",
  setup(m) {
    const b = e.ref(!0), u = e.ref(""), v = e.ref(!1), p = e.ref(""), i = e.ref(""), c = e.ref({ qq: {}, stats: {}, servers: [] }), o = e.ref(null), y = e.ref([]), x = e.ref([]), E = e.ref([]), h = e.ref(""), k = e.ref(""), T = e.ref(""), D = e.ref(0), q = e.ref(null);
    let B = null;
    const j = e.computed(() => c.value?.qq?.status === "online"), F = e.computed(() => {
      const l = c.value?.qq?.status;
      return l === "online" ? c.value?.qq?.selfName ? `已上线：${c.value.qq.selfName}` : "已上线" : l === "connecting" ? "正在连接…" : l === "error" ? "连接失败" : "未连接";
    });
    function Y() {
      return { open: !0, close: !0, restart: !1, offline: !1, recover: !1, join: !1, quit: !1, death: !1, count: !1 };
    }
    function Z() {
      const l = window, n = l.mslxRequest || l.MSLX_API || l.mslxApi || ge;
      return n && typeof n.get == "function" ? n : null;
    }
    const Q = e.ref("");
    function ee(l) {
      if (!l || typeof l != "object") return l;
      if (l.data !== void 0 && (l.status !== void 0 || l.config !== void 0) && (l = l.data), l && typeof l == "object" && l.code !== void 0) {
        if (l.code !== 200) throw new Error(l.message || "请求失败");
        return l.data;
      }
      return l;
    }
    async function d(l, n = {}) {
      const t = (n.method || "GET").toUpperCase(), s = n.body ? JSON.parse(n.body) : void 0, a = Z();
      Q.value = a ? "宿主 mslxRequest" : "浏览器 fetch（未拿到宿主请求实例）";
      let U;
      if (a) {
        const f = { requestToSlaveNode: !1, withToken: !0 };
        U = t === "GET" ? await a.get({ url: S + l }, f) : await a.post({ url: S + l, data: s }, f);
      } else {
        const f = localStorage.getItem("mslx-web-token") || "", C = await fetch(S + l, {
          method: t,
          credentials: "include",
          headers: {
            "Content-Type": "application/json",
            ...f ? { "x-user-token": f } : {}
          },
          body: s ? JSON.stringify(s) : void 0
        });
        if (!C.ok) throw new Error(`请求失败 HTTP ${C.status}${C.status === 401 ? "（认证凭证没带上）" : ""}`);
        U = await C.json();
      }
      return ee(U);
    }
    async function L() {
      u.value = "", b.value = !0;
      try {
        const [l, n, t] = await Promise.all([d("/status"), d("/config"), d("/instances")]);
        c.value = l, o.value = n.config, y.value = t, k.value = (n.config.qq.ownerOpenIds || []).join(`
`), o.value.servers || (o.value.servers = []), await Promise.all([M(), R()]);
      } catch (l) {
        u.value = l?.message || String(l), r.MessagePlugin.error(u.value);
      } finally {
        b.value = !1;
      }
    }
    async function V() {
      try {
        c.value = await d("/status");
      } catch {
      }
    }
    async function M() {
      try {
        x.value = await d("/recent");
      } catch {
      }
    }
    async function R() {
      try {
        const l = await d("/logs?count=200&after=" + D.value);
        l && l.length && (E.value = E.value.concat(l).slice(-200), D.value = l[l.length - 1].seq);
      } catch {
      }
    }
    function w(l) {
      return ((o.value?.qq.intents || 0) & l) !== 0;
    }
    function I(l) {
      o.value && (o.value.qq.intents = w(l) ? o.value.qq.intents & ~l : o.value.qq.intents | l);
    }
    async function te() {
      if (o.value) {
        v.value = !0;
        try {
          o.value.qq.ownerOpenIds = k.value.split(/[\s,，;；]+/).map((l) => l.trim()).filter((l) => l.length > 0), await d("/config", {
            method: "POST",
            body: JSON.stringify({
              config: o.value,
              appSecret: h.value || void 0,
              restartGateway: !0
            })
          }), h.value = "", r.MessagePlugin.success("已保存，正在按新配置连接"), setTimeout(V, 1500);
        } catch (l) {
          r.MessagePlugin.error(l.message);
        } finally {
          v.value = !1;
        }
      }
    }
    async function le(l) {
      if (!l.instanceId) {
        r.MessagePlugin.warning("先在上面选一个实例");
        return;
      }
      const n = `${l.instanceId}`;
      if (p.value !== n) {
        p.value = n;
        try {
          await d("/config/server", {
            method: "POST",
            body: JSON.stringify({ server: JSON.parse(JSON.stringify(l)) })
          }), r.MessagePlugin.success(`「${l.name || "#" + l.instanceId}」已保存`), setTimeout(V, 600);
        } catch (t) {
          r.MessagePlugin.error("保存失败：" + t.message);
        } finally {
          p.value = "";
        }
      }
    }
    async function ae() {
      i.value = "reload";
      try {
        const l = await d("/config/reload", { method: "POST" });
        o.value = l.config, k.value = (l.config.qq.ownerOpenIds || []).join(`
`), h.value = "", r.MessagePlugin.success(l.source === "panel" ? "已读取 MSLX 插件配置并重连" : "面板里还没有配置，读的是数据目录里的副本"), setTimeout(V, 1200);
      } catch (l) {
        r.MessagePlugin.error(l.message);
      } finally {
        i.value = "";
      }
    }
    async function ne() {
      i.value = "reconnect";
      try {
        await d("/gateway/restart", { method: "POST" }), r.MessagePlugin.success("已发起重连，看下面的日志"), setTimeout(V, 1500);
      } catch (l) {
        r.MessagePlugin.error(l.message);
      } finally {
        i.value = "";
      }
    }
    async function oe() {
      i.value = "stop";
      try {
        await d("/gateway/stop", { method: "POST" }), r.MessagePlugin.success("已断开"), setTimeout(V, 500);
      } catch (l) {
        r.MessagePlugin.error(l.message);
      } finally {
        i.value = "";
      }
    }
    async function A(l) {
      i.value = "test";
      try {
        const n = await d("/test", {
          method: "POST",
          body: JSON.stringify({
            groupOpenId: l?.groupOpenId || "",
            channelId: l?.channelId || "",
            text: T.value || void 0
          })
        });
        r.MessagePlugin.success(`已发送，去${n.group ? " 群" : ""}${n.channel ? " 频道" : ""}里看看`);
      } catch (n) {
        r.MessagePlugin.error(n.message);
      } finally {
        i.value = "";
      }
    }
    function ce() {
      if (!o.value) return;
      const l = new Set(o.value.servers.map((t) => t.instanceId)), n = y.value.find((t) => !l.has(t.id)) || y.value[0];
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
    function se(l) {
      o.value?.servers.splice(l, 1);
    }
    function re() {
      o.value?.qq.customCommands.push({ name: "", cmd: "" });
    }
    function J(l, n) {
      const t = x.value.find((s) => s.kind === l);
      if (!t) {
        r.MessagePlugin.warning(l === "group" ? "还没收到过群消息，先把机器人拉进群并 @ 它一下" : "还没收到过频道消息");
        return;
      }
      l === "group" ? n.groupOpenId = t.id : n.channelId = t.id, r.MessagePlugin.success("填好了");
    }
    function ie(l) {
      navigator.clipboard?.writeText(l).then(
        () => r.MessagePlugin.success("已复制"),
        () => r.MessagePlugin.warning("复制失败，手动选中吧")
      );
    }
    function de(l) {
      if (!l) return "-";
      const n = new Date(l), t = (s) => String(s).padStart(2, "0");
      return `${t(n.getMonth() + 1)}-${t(n.getDate())} ${t(n.getHours())}:${t(n.getMinutes())}:${t(n.getSeconds())}`;
    }
    function ue(l) {
      return l === "group" ? "群聊" : l === "c2c" ? "单聊" : "频道";
    }
    let N = null, g = null, G = "";
    return e.onMounted(async () => {
      G = document.documentElement.style.colorScheme, document.documentElement.style.colorScheme = "light", N = document.createElement("meta"), N.name = "color-scheme", N.content = "light", document.head.appendChild(N), g = document.createElement("style"), g.id = "qq-theme-lock", g.textContent = "html,body{background:#F7FBFF !important;color:#14304D !important;}body>#app,body>#root,.mslx-layout,.mslx-container,.el-main,.el-container{background:#F7FBFF !important;color:#14304D !important;}", document.head.appendChild(g), await L(), B = setInterval(async () => {
        await V(), await R(), await M();
      }, 4e3);
    }), e.onUnmounted(() => {
      B && clearInterval(B), N?.remove(), N = null, g?.remove(), g = null, document.documentElement.style.colorScheme = G;
    }), (l, n) => (e.openBlock(), e.createElementBlock("div", { class: "qq-theme" }, [
      e.createElementVNode("section", { class: "card hero" }, [
        e.createElementVNode("div", { class: "hero-top" }, [
          e.createElementVNode("span", {
            class: e.normalizeClass(["dot", j.value ? "dot-ok" : F.value === "连接失败" ? "dot-err" : "dot-idle"])
          }, null, 2),
          e.createElementVNode("h1", { class: "hero-title" }, "QQ 官方机器人"),
          e.createElementVNode("span", {
            class: e.normalizeClass(["chip", j.value ? "chip-ok" : "chip-mute"])
          }, e.toDisplayString(F.value), 3),
          c.value.qq?.appId ? (e.openBlock(), e.createElementBlock("span", {
            key: 0,
            class: "hero-meta"
          }, "AppID " + e.toDisplayString(c.value.qq.appId), 1)) : e.createCommentVNode("", !0),
          e.createElementVNode("div", { class: "hero-actions" }, [
            e.createElementVNode("button", {
              class: "btn-ghost",
              disabled: i.value === "reconnect",
              onClick: ne
            }, "重连", 8, ["disabled"]),
            e.createElementVNode("button", {
              class: "btn-ghost",
              disabled: i.value === "stop",
              onClick: oe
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
        }, "请求方式：" + e.toDisplayString(Q.value) + "　接口：" + e.toDisplayString(S) + "/config", 1)) : e.createCommentVNode("", !0),
        u.value ? (e.openBlock(), e.createElementBlock("div", {
          key: 1,
          class: "actions-row"
        }, [
          e.createElementVNode("button", {
            class: "btn-primary",
            onClick: L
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
                "onUpdate:modelValue": n[1] || (n[1] = (t) => h.value = t),
                class: "input",
                placeholder: o.value?.qq?.appSecret ? `已配置 ${o.value.qq.appSecret}` : "填机器人的 AppSecret"
              }, null, 8, ["placeholder"]), [
                [e.vModelText, h.value]
              ])
            ])
          ]),
          e.createElementVNode("label", { class: "field mt-4" }, [
            e.createElementVNode("span", null, "服主 openid（一行一个，留空则谁都能用管理命令）"),
            e.withDirectives(e.createElementVNode("textarea", {
              "onUpdate:modelValue": n[2] || (n[2] = (t) => k.value = t),
              class: "input mono h-24",
              placeholder: "先在群里 @ 机器人 发「我是谁」拿到自己的 openid，复制过来"
            }, null, 512), [
              [e.vModelText, k.value]
            ])
          ]),
          e.createElementVNode("div", { class: "mt-4" }, [
            e.createElementVNode("div", { class: "field-label" }, "订阅事件"),
            e.createElementVNode("div", { class: "check-list" }, [
              e.createElementVNode("label", { class: "check" }, [
                e.createElementVNode("input", {
                  type: "checkbox",
                  checked: w(W),
                  onChange: n[3] || (n[3] = (t) => I(W))
                }, null, 40, ["checked"]),
                e.createTextVNode(" 群聊 @我 与私聊（必选）")
              ]),
              e.createElementVNode("label", { class: "check" }, [
                e.createElementVNode("input", {
                  type: "checkbox",
                  checked: w(X),
                  onChange: n[4] || (n[4] = (t) => I(X))
                }, null, 40, ["checked"]),
                e.createTextVNode(" 频道里 @我（想在 QQ 频道用就勾上）")
              ]),
              e.createElementVNode("label", { class: "check" }, [
                e.createElementVNode("input", {
                  type: "checkbox",
                  checked: w(K),
                  onChange: n[5] || (n[5] = (t) => I(K))
                }, null, 40, ["checked"]),
                e.createTextVNode(" 频道私信（没开这个权限先别勾，否则会连不上）")
              ])
            ])
          ]),
          e.createElementVNode("div", { class: "actions-row" }, [
            e.createElementVNode("button", {
              class: "btn-primary",
              disabled: v.value,
              onClick: te
            }, e.toDisplayString(v.value ? "保存中…" : "保存并连接"), 9, ["disabled"]),
            e.createElementVNode("button", {
              class: "btn-ghost",
              disabled: i.value === "reload",
              onClick: ae
            }, "从面板重新读取", 8, ["disabled"]),
            e.createElementVNode("button", {
              class: "btn-ghost",
              disabled: i.value === "test",
              onClick: n[6] || (n[6] = (t) => A())
            }, "发条测试消息", 8, ["disabled"]),
            e.withDirectives(e.createElementVNode("input", {
              "onUpdate:modelValue": n[7] || (n[7] = (t) => T.value = t),
              class: "input grow",
              placeholder: "测试内容（留空发默认文案）"
            }, null, 512), [
              [e.vModelText, T.value]
            ])
          ])
        ]),
        e.createElementVNode("section", { class: "card" }, [
          e.createElementVNode("div", { class: "card-head" }, [
            e.createElementVNode("i", { class: "bar" }),
            e.createElementVNode("h2", null, "服务器"),
            e.createElementVNode("button", {
              class: "btn-ghost ml-auto",
              onClick: ce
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
                (e.openBlock(!0), e.createElementBlock(e.Fragment, null, e.renderList(y.value, (a) => (e.openBlock(), e.createElementBlock("option", {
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
                onClick: (a) => se(s)
              }, "移除", 8, ["onClick"]),
              e.createElementVNode("button", {
                class: "mini mini-save",
                disabled: p.value === `${t.instanceId}`,
                onClick: (a) => le(t)
              }, e.toDisplayString(p.value === `${t.instanceId}` ? "保存中…" : "保存这台"), 9, ["disabled", "onClick"])
            ]),
            e.createElementVNode("div", { class: "grid-2 mt-3" }, [
              e.createElementVNode("label", { class: "field" }, [
                e.createElementVNode("span", { class: "field-inline" }, [
                  e.createTextVNode("群 openid "),
                  e.createElementVNode("button", {
                    class: "mini",
                    onClick: (a) => J("group", t)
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
                    onClick: (a) => J("guild", t)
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
                onClick: (a) => q.value = q.value === s ? null : s
              }, e.toDisplayString(q.value === s ? "收起播报设置" : "播报设置"), 9, ["onClick"]),
              e.createElementVNode("button", {
                class: "mini",
                onClick: (a) => A(t)
              }, "往这里发测试", 8, ["onClick"])
            ]),
            q.value === s ? (e.openBlock(), e.createElementBlock("div", {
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
              onClick: re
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
              onClick: M
            }, "刷新")
          ]),
          e.createElementVNode("p", { class: "hint" }, "机器人收到过消息的群、单聊、频道。填配置时直接复制这里的 ID。"),
          x.value.length ? e.createCommentVNode("", !0) : (e.openBlock(), e.createElementBlock("div", {
            key: 0,
            class: "empty"
          }, "还没收到消息。把机器人拉进群，@ 它发一句「帮助」。")),
          (e.openBlock(!0), e.createElementBlock(e.Fragment, null, e.renderList(x.value, (t) => (e.openBlock(), e.createElementBlock("div", {
            key: t.kind + t.id,
            class: "recent-row"
          }, [
            e.createElementVNode("span", { class: "chip chip-soft" }, e.toDisplayString(ue(t.kind)), 1),
            e.createElementVNode("span", { class: "recent-name" }, e.toDisplayString(t.name || "未命名"), 1),
            e.createElementVNode("code", { class: "recent-id" }, e.toDisplayString(t.id), 1),
            e.createElementVNode("span", { class: "recent-time" }, e.toDisplayString(de(t.at)) + " · " + e.toDisplayString(t.hits) + " 次", 1),
            e.createElementVNode("button", {
              class: "mini",
              onClick: (s) => ie(t.id)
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
                E.value = [], D.value = 0;
              })
            }, "清屏")
          ]),
          e.createElementVNode("div", { class: "log-box" }, [
            E.value.length ? e.createCommentVNode("", !0) : (e.openBlock(), e.createElementBlock("div", {
              key: 0,
              class: "log-empty"
            }, "暂无日志")),
            (e.openBlock(!0), e.createElementBlock(e.Fragment, null, e.renderList(E.value, (t) => (e.openBlock(), e.createElementBlock("div", {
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
}), he = (m, b) => {
  const u = m.__vccOpts || m;
  for (const [v, p] of b)
    u[v] = p;
  return u;
}, ke = /* @__PURE__ */ he(Ee, [["__scopeId", "data-v-68b2b239"]]), fe = {
  name: "mslx-plugin-kajiuli-qqbot",
  version: "1.6.0",
  routes: [
    // 侧边栏里的一级菜单「Kajiuli」，展开后才是插件自己的页面，别在顶上占一行
    {
      path: "/kajiuli",
      name: "KajiuliHub",
      component: "HOST_LAYOUT",
      meta: { title: "Kajiuli", icon: "app", roleCode: ["admin", "user"] },
      children: []
    },
    // 挂到 Kajiuli 下面（宿主按 parentName 找父菜单）
    {
      path: "qq-bot",
      parentName: "KajiuliHub",
      name: "PluginQqBot",
      component: ke,
      meta: { title: "QQ 机器人", icon: "chat", roleCode: ["admin", "user"] }
    },
    // 老地址兼容：以前是顶层的 /plugin-qq-bot
    {
      path: "/plugin-qq-bot",
      name: "PluginQqBotLegacy",
      redirect: "/kajiuli/qq-bot",
      meta: { title: "QQ 机器人", hidden: !0, roleCode: ["admin", "user"] }
    }
  ]
};
export {
  fe as pluginConfig
};
