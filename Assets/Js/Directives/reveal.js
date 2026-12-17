const observer = 'IntersectionObserver' in window
    ? new IntersectionObserver(OnIntersect, {
        threshold: 0.15,
        rootMargin: '0px 0px -8% 0px'
    })
    : null

function OnIntersect(entries) {
    for (const entry of entries) {
        if (entry.isIntersecting) {
            entry.target.classList.add('is-revealed')

            observer.unobserve(entry.target)
        }
    }
}

export default {
    mounted(el, binding) {
        el.dataset.reveal = binding.arg || 'fade-up'

        if (binding.value) {
            el.style.setProperty('--reveal-delay', `${binding.value}ms`)
        }

        if (observer) {
            observer.observe(el)
        } else {
            el.classList.add('is-revealed')
        }
    },
    unmounted(el) {
        observer?.unobserve(el)
    }
}
