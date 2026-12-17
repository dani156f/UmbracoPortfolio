<template>

    <section class="page-frame section-spacing">
        <div class="grid items-baseline border-b border-ink pb-6 min-[681px]:grid-cols-[1fr_auto]">
            <h2 v-reveal:slide-left>{{block.title}}</h2>
        </div>
        <div class="mt-10 grid gap-[65px] min-[681px]:mt-[55px] min-[681px]:gap-[70px]">
            <article v-for="(project, i) in block.selectedProjects" :key="i" class="grid gap-[15px] min-[681px]:gap-[clamp(20px,4vw,60px)] min-[951px]:grid-cols-[minmax(320px,0.95fr)_1fr]">
                <div v-reveal:slide-left class="relative self-start overflow-hidden border border-ink shadow-[5px_5px_0_var(--ink)]">
                    <img v-if="project.projectImage" :src="project.projectImage" :alt="project.projectTitle" width="360" height="208" class="block h-auto w-full">
                    <span class="absolute right-3 bottom-3 border border-ink bg-paper px-2 py-1.5 font-mono text-[12px] uppercase">{{ project.projectType }}</span>
                </div>
                <div v-reveal:slide-right="120" class="flex flex-col py-2.5">
                    <p class="font-mono text-[12px] text-portfolio-blue uppercase">{{ project.projectType }}</p>
                    <h3 class="mt-2.5 text-[2.5rem] leading-none font-medium tracking-[-0.05em] min-[681px]:text-[clamp(2rem,4vw,4rem)]">{{ project.projectTitle }}</h3>
                    <div class="mt-[30px] max-w-[500px] text-[15px] leading-[1.7] text-ink/70">{{ project.projectDescription }}</div>
                    <a v-if="project.githubLink"
                       :href="project.githubLink"
                       :aria-label="`View ${project.projectTitle} on GitHub (opens in a new tab)`"
                       target="_blank"
                       rel="noopener noreferrer"
                       class="mt-1 inline-flex min-h-11 items-center gap-1.5 self-start rounded-sm text-sm font-medium text-portfolio-blue underline underline-offset-4 hover:text-ink focus-visible:outline-2 focus-visible:outline-offset-4 focus-visible:outline-portfolio-blue">
                        View on GitHub <span aria-hidden="true">&#8599;</span>
                    </a>
                    <ul aria-label="Project skills" class="mt-[15px] flex flex-wrap gap-[7px] pt-[30px] min-[951px]:mt-auto">
                        <li v-for="(skill, s) in project.usedSkills" v-reveal:pop="300 + s * 40" :key="skill" class="rounded-full border border-line bg-white/25 px-2.5 py-1.5 font-mono text-[12px]">{{ skill }}</li>
                    </ul>
                </div>
            </article>

        </div>

    </section>

</template>

<script>
    export default {

        name: 'Projects',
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
