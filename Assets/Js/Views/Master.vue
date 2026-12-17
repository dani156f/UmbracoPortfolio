<template>

    <div id="top" :inert="introActive">

        <Navigation />

        <main>
            <component :is="block.type" v-for="(block, index) in blocks" :key="index" :block="block" :index="index" :data-scroll-to="block.scrollTo || null"></component>
        </main>

        <Footer />

    </div>

    <Ghost :ready="blocks.length > 0" @intro-change="introActive = $event" />

</template>

<script>

    import Navigation from '../Navigation/Navigation.vue'
    import Footer from '../Navigation/Footer.vue'
    import Ghost from '../Ghost/Ghost.vue'

    export default {

        name: 'Master',
        components: {
            Navigation,
            Footer,
            Ghost
        },
        props: {
            pageId: {
                type: Number,
                required: true
            }
        },
        data() {
            return {
                blocks: [],
                introActive: false
            }
        },
        methods: {
            async GetPageBlocks() {
                const response = await fetch('/umbraco/surface/BlockSurface/GetPageBlocks?pageId=' + this.pageId)

                if (response.ok) {
                    this.blocks = await response.json()
                }
            }
        },
        mounted() {
            this.GetPageBlocks()
        }
    }

</script>
