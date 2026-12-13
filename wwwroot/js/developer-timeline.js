document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll(".dev-timeline-svg-scroll").forEach(function (scroll) {
        var startX = parseFloat(scroll.getAttribute("data-start-x") || "");
        if (!isNaN(startX)) {
            scroll.scrollLeft = Math.max(0, startX - 24);
        }
    });

    var selected = document.querySelector(".dev-timeline-label.is-selected");
    if (!selected) {
        return;
    }

    selected.scrollIntoView({ block: "center", behavior: "smooth" });

    var family = selected.closest(".dev-timeline-family");
    var scroll = family ? family.querySelector(".dev-timeline-svg-scroll") : null;
    var startX = parseFloat(selected.getAttribute("data-start-x") || "");
    if (scroll && !isNaN(startX)) {
        scroll.scrollLeft = Math.max(0, startX - 24);
    }
});
