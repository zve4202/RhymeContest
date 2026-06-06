define(["require", "exports", "./DzenLoaderEventBuses"], function (require, exports, DzenLoaderEventBuses_1) {
    "use strict";
    Object.defineProperty(exports, "__esModule", { value: true });
    exports.DzenLoader = void 0;
    var DZEN_LAYER_NAME = 'dzenArticleLayer';
    var DzenLoader = function DzenLoader () {};

    DzenLoader.prototype.activate = function activate (el) {
        var articleId = el.getAttribute('data-article-id');
        var articleShortLink = el.getAttribute('data-article-short-link');
        var articleHref = el.getAttribute('data-article-href');
        var channelId = el.getAttribute('data-channel-id');
        var channelName = el.getAttribute('data-channel-name');
        var channelShortLink = el.getAttribute('data-channel-short-link');
        var channelHref = el.getAttribute('data-channel-href');
        var feedPosition = +el.getAttribute('data-feed-position');
        var feedType = el.getAttribute('data-feed-type');
        var bindingLink = el.getAttribute('data-binding-link');
        var currentTheme = el.getAttribute('data-ui-theme');
        if (articleId != null) {
            DzenLoaderEventBuses_1.ARTICLE_LOAD.emit({
                articleId: articleId,
                shortLink: articleShortLink,
                href: articleHref,
                feedPosition: feedPosition,
                feedType: feedType,
                bindingLink: bindingLink,
                currentTheme: currentTheme
            });
        }
        if (channelId != null || channelName != null) {
            DzenLoaderEventBuses_1.CHANNEL_LOAD.emit({
                channelId: channelId,
                shortLink: channelShortLink,
                href: channelHref,
                feedType: feedType,
                bindingLink: bindingLink,
                channelName: channelName,
                currentTheme: currentTheme
            });
        }
        if (articleId == null && channelId == null && channelName == null) {
            if (window.OK && window.OK.Layers && window.OK.Layers.isLayerOpened(DZEN_LAYER_NAME)) {
                window.OK.Layers.remove(DZEN_LAYER_NAME);
            }
        }
    };
    exports.DzenLoader = DzenLoader;
});
//# sourceMappingURL=/res/source-maps/js/app/DzenLoader.js.map