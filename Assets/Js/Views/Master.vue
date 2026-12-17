<template>

    <Navigation />

    <main>
        <component :is="block.type" v-for="(block, index) in blocks" :key="index" :block="block" :index="index" :data-scroll-to="block.scrollTo || null"></component>
    </main>

    <Footer />

</template>

<script>

    import Navigation from '../Navigation/Navigation.vue'
    import Footer from '../Navigation/Footer.vue'

    export default {

        name: 'Master',
        components: {
            Navigation,
            Footer
        },
        props: {
            pageId: {
                type: Number,
                required: true
            }
        },
        data() {
            return {
                blocks: []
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
