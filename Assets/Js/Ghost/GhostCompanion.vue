<template>

    <!-- The ghost that stays on the page: click for "boo", drag or use the arrow keys to move him, Home to send him back -->
    <button ref="ghost"
            type="button"
            aria-label="Say boo to the ghost"
            aria-description="Drag or use the arrow keys to move the ghost. Press Home to return him to his starting spot."
            :class="[
                ghostSize,
                held ? 'cursor-grabbing' : 'cursor-grab',
                !held && 'motion-safe:transition-transform motion-safe:duration-500 motion-safe:ease-out'
            ]"
            :style="positionStyle"
            class="fixed z-10 touch-none select-none rounded-md focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#3157d5] motion-safe:translate-y-[var(--ghost-y,0px)]"
            @click="SayBoo"
            @pointerdown="PickUp"
            @pointermove="MoveHeldGhost"
            @pointerup="FinishDrag"
            @pointercancel="FinishDrag"
            @lostpointercapture="FinishDrag"
            @keydown="MoveWithKeyboard">
        <GhostDrawing :surprised="surprised || !!held" :lifted="!!held" :floating="!held && !surprised" />
    </button>

</template>

<script>
    import GhostDrawing from './GhostDrawing.vue'
    import { ghostMotionQuery, ghostSize, KeepGhostInView } from './ghost.js'

    const arrowSteps = {
        ArrowLeft: { x: -1, y: 0 },
        ArrowRight: { x: 1, y: 0 },
        ArrowUp: { x: 0, y: -1 },
        ArrowDown: { x: 0, y: 1 }
    }

    export default {

        name: 'GhostCompanion',
        components: {
            GhostDrawing
        },
        props: {
            // His home spot ({ x, y } in the window), worked out by Ghost.vue
            start: {
                type: Object,
                required: true
            }
        },
        data() {
            return {
                ghostSize,
                surprised: false,
                placed: null, // where he was dropped or moved to
                held: null    // where he is while being dragged
            }
        },
        computed: {
            position() {
                return this.held ?? this.placed ?? this.start
            },
            positionStyle() {
                const { x, y } = this.position

                return { left: `${x}px`, top: `${y}px`, translate: this.held ? 'none' : undefined }
            }
        },
        created() {
            // Not in data(): these change all the time and nothing on screen depends on them directly
            this.drag = null
            this.driftOriginY = 0
            this.suppressClick = false
            this.reactionTimer = null
            this.motion = null
            this.frame = null
            this.lastPointer = null
        },
        methods: {
            SayBoo(event) {
                // A click right after a drag isn't a "boo" (keyboard clicks have detail 0 and always count)
                if (event.detail !== 0 && this.suppressClick) {
                    return
                }

                window.clearTimeout(this.reactionTimer)
                this.surprised = true
                this.reactionTimer = window.setTimeout(() => {
                    this.surprised = false
                }, 480)
            },

            PickUp(event) {
                const element = this.$refs.ghost

                if (!element || event.button !== 0 || !event.isPrimary || this.drag) {
                    return
                }

                const { left, top } = element.getBoundingClientRect()
                const origin = { x: left, y: top }

                element.setPointerCapture(event.pointerId)
                this.drag = { id: event.pointerId, start: { x: event.clientX, y: event.clientY }, origin, moved: false }
                this.suppressClick = false
                this.held = origin
            },

            MoveHeldGhost(event) {
                const element = this.$refs.ghost

                if (!element || !this.drag || event.pointerId !== this.drag.id) {
                    return
                }

                const dx = event.clientX - this.drag.start.x
                const dy = event.clientY - this.drag.start.y

                // Ignore tiny wobbles, so a normal click still counts as a click
                if (!this.drag.moved && Math.hypot(dx, dy) < 5) {
                    return
                }

                this.drag.moved = true
                this.suppressClick = true
                this.held = KeepGhostInView({ x: this.drag.origin.x + dx, y: this.drag.origin.y + dy }, element)
            },

            FinishDrag(event) {
                if (!this.drag || event.pointerId !== this.drag.id) {
                    return
                }

                if (event.type === 'pointerup' && this.drag.moved) {
                    this.MoveHeldGhost(event)
                    this.placed = this.held
                    this.driftOriginY = event.clientY
                    this.Rest()
                }

                this.drag = null
                this.held = null
            },

            MoveWithKeyboard(event) {
                const element = this.$refs.ghost

                if (!element || this.drag) {
                    return
                }

                // Home: back to his starting spot
                if (event.key === 'Home') {
                    event.preventDefault()
                    this.placed = null
                    this.Rest()
                    return
                }

                const direction = arrowSteps[event.key]

                if (!direction) {
                    return
                }

                event.preventDefault()

                const { left, top } = element.getBoundingClientRect()
                const step = event.shiftKey ? 40 : 12

                this.placed = KeepGhostInView({ x: left + direction.x * step, y: top + direction.y * step }, element)
                this.driftOriginY = this.placed.y + element.offsetHeight * (20 / 48)
                this.Rest()
            },

            KeepInView() {
                const element = this.$refs.ghost

                if (!element?.offsetWidth) {
                    return
                }

                if (this.held) {
                    this.held = KeepGhostInView(this.held, element)
                }

                if (this.placed) {
                    this.placed = KeepGhostInView(this.placed, element)
                }
            },

            // Stop following the mouse: float back to his spot and look straight ahead
            Rest() {
                for (const property of ['--ghost-y', '--look-x', '--look-y']) {
                    this.$refs.ghost?.style.removeProperty(property)
                }
            },

            // The mouse can move many times per frame: only update once per frame
            OnPointerMove(event) {
                this.lastPointer = event

                if (!this.frame) {
                    this.frame = requestAnimationFrame(() => {
                        this.frame = null
                        this.Follow(this.lastPointer)
                    })
                }
            },

            // Drifts a little up/down toward the mouse and turns his eyes to it.
            // Sets CSS variables directly instead of Vue data, so moving the mouse never re-renders anything.
            Follow(event) {
                const element = this.$refs.ghost

                if (!element || this.drag || !this.motion?.matches || event.pointerType !== 'mouse' || element.matches(':hover')) {
                    return
                }

                const anchor = this.position
                const eyeHeight = element.offsetHeight * (20 / 48)
                const originY = this.placed ? this.driftOriginY : anchor.y + eyeHeight
                const drift = Math.max(-24, Math.min(24, (event.clientY - originY) * 0.12))
                const target = KeepGhostInView({ x: anchor.x, y: anchor.y + drift }, element)
                const lookX = event.clientX - (target.x + element.offsetWidth / 2)
                const lookY = event.clientY - (target.y + eyeHeight)
                const distance = Math.max(35, Math.hypot(lookX, lookY))

                element.style.setProperty('--ghost-y', `${target.y - anchor.y}px`)
                element.style.setProperty('--look-x', `${(lookX / distance) * 2.3}px`)
                element.style.setProperty('--look-y', `${(lookY / distance) * 2.3}px`)
            }
        },
        mounted() {
            this.motion = window.matchMedia(ghostMotionQuery)

            window.addEventListener('pointermove', this.OnPointerMove, { passive: true })
            window.addEventListener('blur', this.Rest)
            window.addEventListener('resize', this.KeepInView)
            document.documentElement.addEventListener('pointerleave', this.Rest)
            this.motion.addEventListener('change', this.Rest)
        },
        unmounted() {
            window.clearTimeout(this.reactionTimer)
            cancelAnimationFrame(this.frame)

            window.removeEventListener('pointermove', this.OnPointerMove)
            window.removeEventListener('blur', this.Rest)
            window.removeEventListener('resize', this.KeepInView)
            document.documentElement.removeEventListener('pointerleave', this.Rest)
            this.motion?.removeEventListener('change', this.Rest)
        }
    }
</script>
