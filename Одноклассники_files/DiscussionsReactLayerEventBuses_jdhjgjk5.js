define(["OK/EventBus","OK/EventFactoryForEventBus"],function(a,r){
var _ = {};"use strict";var L="discussions-layer-react";var t=a.EventBus.factory(L);var T=function(E){E["FEED_LIKE_UNKNOWN"]="FEED_LIKE_UNKNOWN";E["COLLAGE"]="COLLAGE";E["BIG_LEFT_PICTURE"]="BIG_LEFT_PICTURE";E["SMALL_LEFT_PICTURE"]="SMALL_LEFT_PICTURE";E["NO_PICTURE"]="NO_PICTURE";return E}(T||{});var n=t("open");var C=t("close");var I=t("attachData");_.ATTACH_DATA=I;_.CLOSE=C;_.OPEN=n;_.PreviewMode=T
return _;
});
//# sourceMappingURL=DiscussionsReactLayerEventBuses_jdhjgjk5.js.map
