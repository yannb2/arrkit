// arrkit shell: applies the saved colour set (look) before the page paints. Loaded in <head> by <ArrkitHead />.
(function () {
    var script = document.currentScript;
    var fallback = (script && script.dataset.look) || "classic";
    var saved = null;
    try { saved = localStorage.getItem("arrkit-look"); } catch (e) { }
    document.documentElement.setAttribute("data-arrkit-look", saved || fallback);

    window.arrkit = {
        getLook: function () { return document.documentElement.getAttribute("data-arrkit-look"); },
        setLook: function (look) {
            document.documentElement.setAttribute("data-arrkit-look", look);
            try { localStorage.setItem("arrkit-look", look); } catch (e) { }
        }
    };
})();
