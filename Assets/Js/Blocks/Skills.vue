<template>

    <section class="page-frame section-spacing">
        <div class="grid items-baseline border-b border-ink pb-6 min-[681px]:grid-cols-[1fr_auto]">
            <h2>{{block.title}}</h2>
        </div>
        <div class="grid gap-x-10 gap-y-7 pt-8 sm:grid-cols-3 sm:pt-10">
            <div v-if="block.languageSkills.length" class="min-w-0">
                <h3 class="mb-2 border-b border-[var(--line)] pb-3 font-[family-name:var(--mono)] text-sm font-medium text-[var(--blue)]">Languages</h3>
                <ul class="flex list-none flex-wrap gap-[7px] pt-2" role="list">
                    <li v-for="skill in block.languageSkills" :key="skill" class="rounded-full border border-line bg-white/25 px-2.5 py-1.5 font-mono text-[12px]">{{ skill }}</li>
                </ul>
            </div>
            <div v-if="block.webCmsSkills.length" class="min-w-0">
                <h3 class="mb-2 border-b border-[var(--line)] pb-3 font-[family-name:var(--mono)] text-sm font-medium text-[var(--blue)]">Web &amp; CMS</h3>
                <ul class="flex list-none flex-wrap gap-[7px] pt-2" role="list">
                    <li v-for="skill in block.webCmsSkills" :key="skill" class="rounded-full border border-line bg-white/25 px-2.5 py-1.5 font-mono text-[12px]">{{ skill }}</li>
                </ul>
            </div>
            <div v-if="block.dbToolsSkills.length" class="min-w-0">
                <h3 class="mb-2 border-b border-[var(--line)] pb-3 font-[family-name:var(--mono)] text-sm font-medium text-[var(--blue)]">Databases &amp; tools</h3>
                <ul class="flex list-none flex-wrap gap-[7px] pt-2" role="list">
                    <li v-for="skill in block.dbToolsSkills" :key="skill" class="rounded-full border border-line bg-white/25 px-2.5 py-1.5 font-mono text-[12px]">{{ skill }}</li>
                </ul>
            </div>
        </div>
    </section>

</template>

<script>
        export default {

            name: 'Skills',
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
