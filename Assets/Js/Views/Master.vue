<template>

    <main>
        <component :is="block.type" v-for="(block, index) in blocks" :key="index" :block="block" :index="index"></component>
    </main>

</template>

<script>

    export default {

        name: 'Master',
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
