import QqPage from './views/QqPage.vue';
import './style.css';

export const pluginConfig = {
    name: 'mslx-plugin-kajiuli-qqbot',
    version: '1.6.0',

    routes: [
        // 侧边栏里的一级菜单「Kajiuli」，展开后才是插件自己的页面，别在顶上占一行
        {
            path: '/kajiuli',
            name: 'KajiuliHub',
            component: 'HOST_LAYOUT',
            meta: { title: 'Kajiuli', icon: 'app', roleCode: ['admin', 'user'] },
            children: [],
        },
        // 挂到 Kajiuli 下面（宿主按 parentName 找父菜单）
        {
            path: 'qq-bot',
            parentName: 'KajiuliHub',
            name: 'PluginQqBot',
            component: QqPage,
            meta: { title: 'QQ 机器人', icon: 'chat', roleCode: ['admin', 'user'] },
        },
        // 老地址兼容：以前是顶层的 /plugin-qq-bot
        {
            path: '/plugin-qq-bot',
            name: 'PluginQqBotLegacy',
            redirect: '/kajiuli/qq-bot',
            meta: { title: 'QQ 机器人', hidden: true, roleCode: ['admin', 'user'] },
        },
    ],
};
