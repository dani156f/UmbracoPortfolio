import '../Css/App.css'
import { createApp } from 'vue'
import Master from './Views/Master.vue'
import reveal from './Directives/reveal.js'

const el = document.getElementById('app')

if (el) {
    const app = createApp(Master, { pageId: Number(el.dataset.pageId) })

    // Scroll animations: v-reveal can be used in every component
    app.directive('reveal', reveal)

    // Every file in Blocks/ is registered automatically under its file name,
    // so Blocks/Hero.vue renders a block whose C# Type is "Hero".
    const blocks = import.meta.glob('./Blocks/*.vue', { eager: true })

    for (const [path, module] of Object.entries(blocks)) {
        const name = path.split('/').pop().replace('.vue', '')
        app.component(name, module.default)
    }

    app.mount(el)
}
