<template>

    <GhostCompanion v-if="!introActive && ghostStart" :start="ghostStart" />
    <GhostArrival v-if="introActive" :landing="ghostStart" @finish="CloseIntro" />

</template>

<script>
    import GhostArrival from './GhostArrival.vue'
    import GhostCompanion from './GhostCompanion.vue'
    import { ghostIntroKey, ghostSideQuery, KeepGhostInView, reducedMotionQuery } from './ghost.js'

    export default {

        name: 'Ghost',
        components: {
            GhostArrival,
            GhostCompanion
        },
        props: {
            ready: {
                type: Boolean,
                default: false
            }
        },
        emits: ['intro-change'],
        data() {
            return {
                introActive: this.ShouldPlayIntro(),
                ghostStart: null
            }
        },
        watch: {
            introActive: {
                handler(active) {
                    this.$emit('intro-change', active)
                },
                immediate: true
            },
            ready(isReady) {
                if (isReady) {
                    this.$nextTick(this.WatchPerch)
                }
            }
        },
        methods: {
            ShouldPlayIntro() {
                if (window.matchMedia(reducedMotionQuery).matches || window.location.hash) {
                    return false
                }

                try {
                    return window.sessionStorage.getItem(ghostIntroKey) !== '1'
                } catch {
                    return true
                }
            },

            CloseIntro() {
                this.introActive = false
            },

            LocateGhostStart() {
                if (this.sidePerch.matches) {
                    this.ghostStart = { x: 8, y: window.innerHeight * 0.55 }
                    return
                }

                const perch = document.querySelector('[data-ghost-perch]')

                if (!perch) {
                    return
                }

                const { left, top } = perch.getBoundingClientRect()

                this.ghostStart = KeepGhostInView({ x: left, y: top + window.scrollY }, perch)
            },

            WatchPerch() {
                this.LocateGhostStart()

                const perch = document.querySelector('[data-ghost-perch]')

                if (perch) {
                    this.perchObserver?.disconnect()
                    this.perchObserver = new ResizeObserver(this.LocateGhostStart)
                    this.perchObserver.observe(perch)
                    this.perchObserver.observe(perch.parentElement)
                }
            }
        },
        mounted() {
            this.sidePerch = window.matchMedia(ghostSideQuery)

            this.LocateGhostStart()

            if (this.ready) {
                this.WatchPerch()
            }

            window.addEventListener('resize', this.LocateGhostStart)
            this.sidePerch.addEventListener('change', this.LocateGhostStart)
        },
        unmounted() {
            this.perchObserver?.disconnect()
            window.removeEventListener('resize', this.LocateGhostStart)
            this.sidePerch.removeEventListener('change', this.LocateGhostStart)
        }
    }
</script>
