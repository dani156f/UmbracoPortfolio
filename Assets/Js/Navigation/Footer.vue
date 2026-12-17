<template>

    <footer class="page-frame grid gap-[30px] bg-lime-paper px-[clamp(24px,6vw,82px)] pt-[52px] pb-[30px] min-[681px]:grid-cols-[1fr_auto]">
        <div>
            <p class="font-mono text-[12px] uppercase">Want to get in touch?</p>
            <a v-if="settings.footerEmail" :href="`mailto:${settings.footerEmail}`" class="mt-2 inline-block text-[clamp(1.7rem,4vw,3.6rem)] font-medium tracking-[-0.05em] underline decoration-2 underline-offset-[6px]">{{settings.footerEmail}}</a>
        </div>
        <div class="mt-2.5 flex gap-5 self-end font-mono text-[12px] min-[681px]:mt-0">
            <a v-if="settings.footerGithub" :href="settings.footerGithub" target="_blank" rel="noreferrer">GitHub ↗</a>
            <a v-if="settings.footerLinkedIn" :href="settings.footerLinkedIn" target="_blank" rel="noreferrer">LinkedIn ↗</a>
        </div>
        <p class="col-span-full mt-10 border-t border-line pt-[18px] font-mono text-[12px] text-ink/55 uppercase">Made by Daniel Sloth · 2026</p>
    </footer>

</template>

<script>
    export default {

        name: 'Footer',
        data() {
            return {
                settings: {}
            }
        },
        methods: {
            async GetSettings() {
                const response = await fetch('/umbraco/surface/SettingsSurface/GetSettings')

                if (response.ok) {
                    this.settings = await response.json()
                }
            }
        },
        mounted() {
            this.GetSettings()
        }
    }
</script>
