/* 站点共用脚本：主题切换 / 移动端菜单 / 页面过渡 / 项目卡片切换 */
(function () {
  "use strict";

  var root = document.documentElement;

  /* ---------- 1. 深色 / 浅色主题 ---------- */
  var KEY = "liu-yuefei-theme";
  var saved = null;
  try {
    saved = localStorage.getItem(KEY);
  } catch (e) {}
  if (saved === "dark" || saved === "light") {
    root.setAttribute("data-theme", saved);
  }

  var toggle = document.querySelector("[data-theme-toggle]");

  function paintToggle() {
    if (!toggle) return;
    var dark = root.getAttribute("data-theme") === "dark";
    toggle.textContent = dark ? "☀" : "☾";
    toggle.setAttribute("aria-pressed", dark ? "true" : "false");
    toggle.setAttribute("aria-label", dark ? "切换到浅色模式" : "切换到深色模式");
  }

  paintToggle();

  if (toggle) {
    toggle.addEventListener("click", function () {
      var next = root.getAttribute("data-theme") === "dark" ? "light" : "dark";
      root.setAttribute("data-theme", next);
      try {
        localStorage.setItem(KEY, next);
      } catch (e) {}
      paintToggle();
    });
  }

  /* ---------- 2. 移动端菜单 ---------- */
  var nav = document.getElementById("siteNav");
  var burger = document.querySelector(".nav-burger");

  if (nav && burger) {
    burger.addEventListener("click", function () {
      var open = nav.classList.toggle("is-open");
      burger.setAttribute("aria-expanded", open ? "true" : "false");
      burger.setAttribute("aria-label", open ? "关闭菜单" : "打开菜单");
    });
  }

  /* ---------- 3. 页面切换过渡 ---------- */
  var reduce = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

  document.addEventListener("click", function (e) {
    if (e.defaultPrevented || e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) return;

    var a = e.target.closest ? e.target.closest("a[href]") : null;
    if (!a || a.target === "_blank" || a.hasAttribute("download")) return;

    var url;
    try {
      url = new URL(a.href, location.href);
    } catch (err) {
      return;
    }
    if (url.origin !== location.origin) return;
    if (url.pathname === location.pathname && url.search === location.search) return;

    e.preventDefault();
    if (reduce) {
      location.href = a.href;
      return;
    }
    document.body.classList.add("is-leaving");
    window.setTimeout(function () {
      location.href = a.href;
    }, 170);
  });

  window.addEventListener("pageshow", function () {
    document.body.classList.remove("is-leaving");
  });

  /* ---------- 4. 卡片切换（作品 / 课程实验） ---------- */
  function setupTabs(cardAttr, panelAttr) {
    var cards = Array.prototype.slice.call(document.querySelectorAll("[" + cardAttr + "]"));
    if (!cards.length) return null;

    var panels = Array.prototype.slice.call(document.querySelectorAll("[" + panelAttr + "]"));

    function render(slug) {
      var known = cards.some(function (card) {
        return card.getAttribute(cardAttr) === slug;
      });
      if (!known) slug = cards[0].getAttribute(cardAttr);

      cards.forEach(function (card) {
        card.setAttribute(
          "aria-selected",
          String(card.getAttribute(cardAttr) === slug)
        );
      });

      panels.forEach(function (panel) {
        panel.hidden = panel.getAttribute(panelAttr) !== slug;
      });
    }

    cards.forEach(function (card) {
      card.addEventListener("click", function () {
        var slug = card.getAttribute(cardAttr);
        if (location.hash !== "#" + slug) {
          history.pushState(null, "", "#" + slug);
        }
        render(slug);
      });
    });

    return render;
  }

  var groups = [
    setupTabs("data-project", "data-panel"),
    setupTabs("data-lab", "data-lab-panel"),
    setupTabs("data-ds", "data-ds-panel")
  ].filter(Boolean);

  if (!groups.length) return;

  function fromHash() {
    var slug = (location.hash || "").replace(/^#/, "");
    groups.forEach(function (render) {
      render(slug);
    });
  }

  window.addEventListener("hashchange", fromHash);
  window.addEventListener("popstate", fromHash);
  fromHash();
})();
