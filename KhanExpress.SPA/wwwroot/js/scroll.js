window.scrollToSection = (id, offset) => {
    const element = document.getElementById(id);
    if (element) {
        const topPos = element.offsetTop - offset;
        window.scrollTo({ top: topPos, behavior: 'smooth' });
    }
};
