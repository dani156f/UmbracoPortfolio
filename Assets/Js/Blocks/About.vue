<template>

    <section class="page-frame grid bg-portfolio-blue text-white min-[681px]:grid-cols-[0.8fr_1.2fr]">
        <div class="border-b border-white/35 px-6 py-[50px] min-[681px]:border-r min-[681px]:border-b-0 min-[681px]:p-[clamp(40px,6vw,80px)]">
            <h2 v-reveal:slide-left>{{block.title}}</h2>
        </div>
        <div class="px-6 py-[50px] min-[681px]:p-[clamp(40px,6vw,80px)]">
            <p v-reveal="150" class="max-w-[650px] text-[clamp(1.35rem,2.4vw,2rem)] leading-[1.35] tracking-[-0.025em]">
                {{block.largeText}}
            </p>
            <p v-reveal:fade-in="400" class="mt-8 max-w-[650px] text-[15px] leading-[1.7] text-white/65">
                {{block.smallText}}
            </p>
        </div>
    </section>

</template>

<script>
    export default {

        name: 'About',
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
