// Shared values for the ghost components.

// Big screens with a mouse: the ghost sits at the left edge of the window.
// Everything else: it sits next to the hero title (the [data-ghost-perch] span in Hero.vue).
export const ghostSideQuery = '(min-width: 1150px) and (min-height: 420px) and (pointer: fine)'

// When the ghost may follow the mouse
export const ghostMotionQuery = `${ghostSideQuery} and (prefers-reduced-motion: no-preference)`
export const reducedMotionQuery = '(prefers-reduced-motion: reduce)'

// Set in sessionStorage once the intro has played, so it only plays once per visit
export const ghostIntroKey = 'portfolio-ghost-intro-seen'

export const ghostSize =
    'h-[var(--ghost-height,55px)] w-[var(--ghost-width,48px)] min-[1440px]:[--ghost-height:64px] min-[1440px]:[--ghost-width:56px]'

export const ghostHome = `top-[55vh] left-2 ${ghostSize}`

// Moves a point ({ x, y }) so the element stays inside the window and below the sticky header
export function KeepGhostInView(point, element) {
    const margin = 8
    const headerBottom = document.querySelector('[data-site-header]')?.getBoundingClientRect().bottom ?? 0
    const maxX = Math.max(margin, document.documentElement.clientWidth - element.offsetWidth - margin)
    const maxY = Math.max(margin, window.innerHeight - element.offsetHeight - margin)
    const minY = Math.min(maxY, Math.max(margin, headerBottom + margin))

    return {
        x: Math.min(maxX, Math.max(margin, point.x)),
        y: Math.min(maxY, Math.max(minY, point.y))
    }
}
