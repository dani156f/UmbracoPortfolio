<template>

    <header ref="header" data-site-header class="sticky top-0 z-20 mx-auto flex max-w-[1380px] flex-col items-start gap-x-8 border-b border-[var(--line)] bg-[var(--paper)] px-5 py-2.5 min-[681px]:flex-row min-[681px]:items-center min-[681px]:justify-between min-[681px]:px-[clamp(24px,6vw,82px)] min-[681px]:py-4 min-[951px]:border-x">
        <a href="#top" class="inline-flex min-h-11 items-center decoration-[#3157d5] decoration-2 underline-offset-[5px] hover:underline focus-visible:outline-2 focus-visible:outline-[#3157d5] text-lg font-semibold tracking-[-0.035em]">Daniel Sloth</a>
        <nav aria-label="Main navigation" class="flex flex-wrap gap-x-4 text-sm min-[681px]:gap-x-7">
            <button v-for="name in navBtns" :key="name" type="button" @click="ScrollToBlock(name)" class="inline-flex min-h-11 cursor-pointer items-center decoration-[#3157d5] decoration-2 underline-offset-[5px] hover:underline focus-visible:outline-2 focus-visible:outline-[#3157d5]">
                {{name}}
            </button>
        </nav>
    </header>

</template>

<script>
    export default {

        name: 'Navigation',
        data() {
            return {
                navBtns: []
            }
        },
        methods: {
            async GetNavBtns() {
                const response = await fetch('/umbraco/surface/SettingsSurface/GetSettings')

                if (response.ok) {
                    const settings = await response.json()
                    this.navBtns = settings.navBtns ?? []
                }
            },

            ScrollToBlock(name) {
                const target = [...document.querySelectorAll('[data-scroll-to]')]
                    .find(el => el.dataset.scrollTo.trim().toLowerCase() === name.toLowerCase())

                if (!target) {
                    return
                }

                const top = target.getBoundingClientRect().top + window.scrollY - this.$refs.header.offsetHeight

                window.scrollTo({ top, behavior: 'smooth' })
            }
        },
        mounted() {
            this.GetNavBtns()
        }
    }
</script>
