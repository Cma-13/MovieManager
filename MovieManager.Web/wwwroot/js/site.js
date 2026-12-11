// Movie Manager — small UI niceties. No effect on forms, data or routing.

(function () {
  // 1. Highlight the current section in the navbar (Dashboard / Movies / Actors / Roles).
  try {
    var firstSegment = function (path) {
      var parts = (path || "/").split("/").filter(Boolean);
      return parts.length ? parts[0].toLowerCase() : "";
    };

    var current = firstSegment(window.location.pathname);
    if (current === "home") current = "";

    document.querySelectorAll(".navbar .navbar-nav .nav-link").forEach(function (link) {
      var target = firstSegment(new URL(link.href, window.location.origin).pathname);
      if (target === "home") target = "";
      if (target === current) {
        link.classList.add("active");
        link.setAttribute("aria-current", "page");
      }
    });
  } catch (e) { /* purely cosmetic - ignore */ }

  // 2. Success messages fade away on their own after 5 seconds.
  //    Error messages stay until dismissed.
  try {
    document.querySelectorAll(".alert-success").forEach(function (alertEl) {
      setTimeout(function () {
        if (window.bootstrap && bootstrap.Alert && document.body.contains(alertEl)) {
          bootstrap.Alert.getOrCreateInstance(alertEl).close();
        }
      }, 5000);
    });
  } catch (e) { /* purely cosmetic - ignore */ }
})();
