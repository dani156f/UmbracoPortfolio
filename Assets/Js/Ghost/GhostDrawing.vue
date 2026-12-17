<template>
    <svg aria-hidden="true" focusable="false" viewBox="0 -10 42 58" class="pointer-events-none absolute bottom-0 left-0 h-[120.83%] w-full overflow-visible">
        <!-- Shadow -->
        <ellipse cx="21" cy="44" :rx="surprised || lifted ? 8 : 11" ry="2" fill="#1d1e1c" :opacity="lifted ? 0.14 : 0.2" />

        <g class="origin-center [transform-box:fill-box] motion-safe:transition-transform motion-safe:duration-200"
           :class="lifted
               ? 'drop-shadow-[0_3px_3px_#1d1e1c40] motion-safe:-translate-y-2 motion-safe:-rotate-6 motion-safe:scale-110'
               : { 'motion-safe:-translate-y-1.5': surprised, 'motion-safe:animate-[ghost-bob_2s_ease-in-out_infinite]': floating }">
            <!-- Body -->
            <path d="M7 33V18a14 14 0 0 1 28 0v15c0 3-2 4-4 2l-3-3-4 4a4 4 0 0 1-6 0l-4-4-3 3c-2 2-4 1-4-2Z" fill="#fffdf6" stroke="#1d1e1c" stroke-width="1.5" stroke-linejoin="round" />
            <!-- Cheeks -->
            <path d="M10 24h3m16 0h3" stroke="#ff6b4a" stroke-width="1.5" stroke-linecap="round" />
            <!-- Mouth when surprised -->
            <ellipse v-if="surprised" cx="21" cy="26" rx="2" ry="2.6" fill="#1d1e1c" />
            <!-- Eyes: moved toward the mouse by --look-x / --look-y, set in GhostCompanion -->
            <g class="motion-safe:translate-x-[var(--look-x,0px)] motion-safe:translate-y-[var(--look-y,0px)] motion-safe:transition-transform motion-safe:duration-150">
                <circle cx="16.5" cy="20" :r="surprised ? 2.1 : 1.6" fill="#1d1e1c" />
                <circle cx="25.5" cy="20" :r="surprised ? 2.1 : 1.6" fill="#1d1e1c" />
            </g>
        </g>
    </svg>

</template>

<script>
    export default {

        name: 'GhostDrawing',
        props: {
            surprised: {
                type: Boolean,
                default: false
            },
            lifted: {
                type: Boolean,
                default: false
            },
            floating: {
                type: Boolean,
                default: false
            }
        }
    }
</script>
