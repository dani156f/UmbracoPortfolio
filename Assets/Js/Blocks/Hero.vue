<template>

    <section class="page-frame relative grid border-b border-line min-[951px]:min-h-[655px] min-[951px]:grid-cols-[minmax(0,1fr)_310px]">
        <div class="flex flex-col justify-center px-[22px] pt-[65px] pb-[55px] min-[681px]:px-[clamp(32px,6vw,90px)] min-[681px]:py-[72px]">
            <p v-reveal>{{block.introText}}</p>
            <div class="flex items-center gap-3 sm:gap-4">
                <div v-reveal="120" class="mt-6 min-w-0" v-html="block.header"></div>
                <!-- Empty spot next to the title where the ghost sits on smaller screens (see Ghost/Ghost.vue) -->
                <span data-ghost-perch aria-hidden="true" :class="ghostSize" class="mt-6 shrink-0 [@media(min-width:1150px)_and_(min-height:420px)_and_(pointer:fine)]:hidden" />
            </div>
            <div v-reveal="260" class="mt-[45px] grid max-w-[720px] gap-[30px] border-t border-line pt-[22px] min-[681px]:mt-[60px] min-[681px]:grid-cols-2 min-[681px]:gap-[50px]">
                <p class="max-w-[370px] text-[15px] leading-[1.65]">{{block.infoText}}</p>
                <dl class="grid gap-3.5 text-[12px]">
                    <div class="grid grid-cols-2 gap-[15px]">
                        <dt class="font-mono text-ink/50 uppercase">Current semester</dt>
                        <dd>{{block.semester}}</dd>
                    </div>
                    <div class="grid grid-cols-2 gap-[15px]">
                        <dt class="font-mono text-ink/50 uppercase">Main interests</dt>
                        <dd>{{block.interests}}</dd>
                    </div>
                </dl>
            </div>
        </div>
        <div v-reveal:drop-in="400" class="relative mb-[65px] ml-6 w-[calc(100%-48px)] rotate-[1.5deg] self-center border border-ink bg-[#fffdf6] px-[22px] pt-[27px] pb-5 shadow-[7px_7px_0_var(--ink)] min-[681px]:mb-[70px] min-[681px]:ml-[70px] min-[681px]:w-[min(420px,calc(100%-70px))] min-[681px]:px-7 min-[681px]:pt-8 min-[681px]:pb-6 min-[951px]:m-0 min-[951px]:w-[calc(100%+20px)] min-[951px]:-translate-x-[50px]" aria-label="Quick facts">
            <span class="absolute -top-[17px] left-[calc(50%-42px)] h-[29px] w-[84px] -rotate-3 bg-[#8ca8ff]/72" aria-hidden="true" />
            <p>{{block.stickyNoteTitle}}</p>
            <ul class="mt-[25px]">
                <li class="flex gap-3 border-b border-dashed border-line py-3 text-[13px]">
                    <span class="font-mono text-[12px] text-ink/40">01</span> {{block.stickyNoteOne}}
                </li>
                <li class="flex gap-3 border-b border-dashed border-line py-3 text-[13px]">
                    <span class="font-mono text-[12px] text-ink/40">02</span> {{block.stickyNoteTwo}}
                </li>
                <li class="flex gap-3 border-b border-dashed border-line py-3 text-[13px]">
                    <span class="font-mono text-[12px] text-ink/40">03</span> {{block.stickyNoteThree}}
                </li>
            </ul>
        </div>
    </section>

</template>

<script>

    import { ghostSize } from '../Ghost/ghost.js'

    export default {

        name: 'Hero',
        props: {
            block: {
                type: Object
            },
            index: {
                type: Number
            }
        },
        data() {
            return {
                ghostSize
            }
        }
    }

</script>
