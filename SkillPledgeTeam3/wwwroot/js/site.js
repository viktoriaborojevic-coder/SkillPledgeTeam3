// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

const themeToggle = document.querySelector("[data-theme-toggle]");

if (themeToggle) {
  const themeRoot = document.documentElement;
  const storageKey = "skillpledge-theme";
  const isDark = themeRoot.dataset.theme === "dark";

  themeToggle.setAttribute("aria-pressed", String(isDark));

  themeToggle.addEventListener("click", () => {
    const enableDarkTheme = themeRoot.dataset.theme !== "dark";
    themeRoot.dataset.theme = enableDarkTheme ? "dark" : "light";
    themeToggle.setAttribute("aria-pressed", String(enableDarkTheme));

    try {
      localStorage.setItem(storageKey, enableDarkTheme ? "dark" : "light");
    } catch (error) {
      console.error("Unable to save the theme preference.", error);
    }
  });
}
