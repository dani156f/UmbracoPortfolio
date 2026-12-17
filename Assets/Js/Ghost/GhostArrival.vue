<template>

    <!-- The intro: a blue screen fades away while the ghost flies in and lands where the companion will sit -->
    <div class="fixed inset-0 z-50 overflow-hidden">
        <div aria-hidden="true"
             class="absolute inset-0 bg-[var(--blue)] motion-safe:animate-[ghost-reveal_1500ms_ease-in-out_both]"
             @animationend="Finish" />
        <div aria-hidden="true"
             :class="ghostHome"
             :style="landingStyle"
             class="pointer-events-none absolute motion-safe:animate-[ghost-arrival_1500ms_linear_both] motion-reduce:top-1/2 motion-reduce:left-1/2 motion-reduce:-translate-1/2 motion-reduce:scale-150">
            <GhostDrawing />
        </div>
    </div>

</template>

<script>
    import GhostDrawing from './GhostDrawing.vue'
    import { ghostHome, ghostIntroKey, reducedMotionQuery } from './ghost.js'

    export default {

        name: 'GhostArrival',
        components: {
            GhostDrawing
        },
        props: {
            // Where the ghost should land ({ x, y }); the companion appears there afterwards
            landing: {
                type: Object,
                default: null
            }
        },
        emits: ['finish'],
        data() {
            return {
                ghostHome
            }
        },
        computed: {
            landingStyle() {
                if (!this.landing) {
                    return null
                }

                return {
                    '--ghost-exit-x': `calc(${this.landing.x}px - 0.5rem)`,
                    '--ghost-exit-y': `calc(${this.landing.y}px - 55vh)`
                }
            }
        },
        methods: {
            Finish() {
                this.$emit('finish')
            },
            OnKeyDown(event) {
                // Escape skips the intro
                if (event.key === 'Escape') {
                    this.Finish()
                }
            }
        },
        mounted() {
            try {
                window.sessionStorage.setItem(ghostIntroKey, '1')
            } catch {
                // The intro still works if session storage is unavailable
            }

            this.motion = window.matchMedia(reducedMotionQuery)

            // Backup in case the animation never ends (e.g. animations turned off)
            this.timer = window.setTimeout(this.Finish, 1800)
            window.addEventListener('keydown', this.OnKeyDown)
            this.motion.addEventListener('change', this.Finish)
        },
        unmounted() {
            window.clearTimeout(this.timer)
            window.removeEventListener('keydown', this.OnKeyDown)
            this.motion?.removeEventListener('change', this.Finish)
        }
    }
</script>
