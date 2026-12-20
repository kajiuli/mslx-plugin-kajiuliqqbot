import QqPage from './views/QqPage.vue';
import './style.css';

export const pluginConfig = {
    name: 'mslx-plugin-kajiuli-qqbot',
    version: '1.6.1',

    routes: [
        // 一级菜单「Kajiuli」，折叠起来，展开才是插件自己的页面（和 KOOK 插件同一写法）
        // 子路由必须直接写在 children 里：宿主的 parentName 只认「已经进侧边栏」的菜单，
        // 指本插件自己声明的一级菜单会解析不到，整条子路由被跳过 → 没有箭头、点进去空白
        {
            path: '/kajiuli',
            name: 'KajiuliQqBase',
            component: 'HOST_LAYOUT',
            redirect: '/kajiuli/qq-bot',
            meta: { title: 'Kajiuli', icon: 'app', roleCode: ['admin', 'user'] },
            children: [
                {
                    path: 'qq-bot',
                    name: 'PluginQqBot',
                    component: QqPage,
                    meta: { title: 'QQ 机器人', icon: 'chat', roleCode: ['admin', 'user'] },
                },
            ],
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
