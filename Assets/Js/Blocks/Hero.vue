<template>

    <section class="px-5 py-24 md:py-32">

        <div class="max-w-4xl mx-auto">

            <h1 class="font-display text-4xl md:text-6xl font-bold text-brand mb-6">{{ block.title }}</h1>

            <div class="text-lg text-gray-700" v-html="block.text"></div>

        </div>

    </section>

</template>

<script>

    export default {

        name: 'Hero',
        props: {
            block: {
                type: Object
            },
            index: {
                type: Number
            }
        }
    }

</script>
