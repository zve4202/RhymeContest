define(["OK/EventBus","OK/EventFactoryForEventBus"],function(P,n){
var _ = {};"use strict";var t="auth.login.popup";var O=P.EventBus.factory(t);var r=O("authLoginPopupOpen");var E=O("authLoginPopupClose");var a=O("oauthErrorHandler");_.AUTH_LOGIN_POPUP_CLOSE=E;_.AUTH_LOGIN_POPUP_OPEN=r;_.OAUTH_ERROR_HANDLER=a
return _;
});
//# sourceMappingURL=AuthLoginPopupEventBuses_norc9e6m.js.map
