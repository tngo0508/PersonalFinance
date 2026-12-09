/**
 * Shared JavaScript utilities for the Personal Finance application.
 * Provides the escaping, parsing and antiforgery-token helpers used across modules. Money and number formatting
 * lives in core/i18n.js (PFI18n), which knows the page culture and currency.
 */
(function (global) {
    'use strict';

    /**
     * Escape HTML special characters to prevent XSS when inserting user-controlled data.
     * @param {*} value - The value to escape.
     * @returns {string} HTML-escaped string.
     */
    function escapeHtml (value) {
        return String(value === null || value === undefined ? '' : value)
            .replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;').replace(/'/g, '&#39;');
    }

    /**
     * Safely parse a string to float, returning a default value if parsing fails.
     * @param {string|number} str - The value to parse.
     * @param {number} [defaultValue=0] - The default value if parsing fails.
     * @returns {number} The parsed number or the default value.
     */
    function safeParseFloat (str, defaultValue) {
        if (defaultValue === undefined) { defaultValue = 0; }
        const num = parseFloat(str);
        return isNaN(num) ? defaultValue : num;
    }

    /**
     * Get the antiforgery token to send as the RequestVerificationToken header on state-changing requests:
     * the form field inside container (or the page) if present, otherwise the layout's meta tag.
     * @param {ParentNode} [container] - Element to look in first for a __RequestVerificationToken form field.
     * @returns {string} The token, or an empty string when the page has none.
     */
    function getAntiForgeryToken (container) {
        const input = (container || document).querySelector('input[name="__RequestVerificationToken"]');
        if (input && input.value) {
            return input.value;
        }
        const meta = document.querySelector('meta[name="__RequestVerificationToken"]');
        return meta ? meta.getAttribute('content') || '' : '';
    }

    // Expose utilities on the global object
    global.PFUtils = {
        getAntiForgeryToken: getAntiForgeryToken,
        escapeHtml: escapeHtml,
        safeParseFloat: safeParseFloat
    };

})(window);
