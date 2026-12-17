<template>

    <section class="page-frame section-spacing grid grid-cols-1">
        <div class="grid items-baseline border-b border-ink pb-6 min-[681px]:grid-cols-[1fr_auto]">
            <h2 v-reveal:slide-left>{{block.title}}</h2>
        </div> 
        <div class="mt-[45px] max-w-[880px] min-[681px]:mt-[55px] min-[681px]:ml-[55px]">
            <article v-for="(experience, i) in block.selectedExperiences" :key="i" v-reveal="i * 120" class="grid min-h-[180px] grid-cols-[115px_22px_minmax(0,1fr)] min-[681px]:grid-cols-[180px_30px_minmax(0,1fr)]">
                <time class="pt-1 font-mono text-[12px] text-ink/55">{{experience.experienceTimeline}}</time>
                <span v-reveal:draw-down="i * 120 + 150" class="relative border-l border-ink before:absolute before:top-[3px] before:-left-1.5 before:size-[11px] before:rounded-full before:border before:border-ink before:bg-lime-paper" aria-hidden="true" />
                <div class="pb-[45px]">
                    <h3 class="text-[25px] font-medium tracking-[-0.035em]">{{ experience.experienceTitle }}</h3>
                    <p class="mt-1 text-[13px] text-portfolio-blue">{{ experience.experienceLocation }}</p>
                    <p class="mt-[18px] max-w-[530px] text-[14px] leading-[1.65] text-ink/62">{{ experience.experienceDescription }}</p>
                </div>
            </article>

        </div>
    </section>

</template>

<script>
    export default {

        name: 'Experiences',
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
