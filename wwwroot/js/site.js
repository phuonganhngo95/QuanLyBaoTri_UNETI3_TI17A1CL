// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Give scaffolded tables the same horizontal scrolling behavior as the newer pages.
document.querySelectorAll(".qt-content table").forEach((table) => {
    if (table.closest(".table-responsive")) return;

    const wrapper = document.createElement("div");
    wrapper.className = "table-responsive qt-auto-table-responsive";
    table.parentNode.insertBefore(wrapper, table);
    wrapper.appendChild(table);
});
