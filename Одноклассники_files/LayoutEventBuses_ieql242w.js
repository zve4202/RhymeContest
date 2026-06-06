define(["OK/EventBus","OK/EventFactoryForEventBus"],function(t,u){
var E = {};"use strict";var a="layout.events";var N=t.EventBus.factory(a);var e=N("updateCounter");var n=N("updateMenuSwitch");var _=N("openNavigationMenu");var v=N("closeNavigationMenu");E.CLOSE_NAVIGATION_MENU=v;E.OPEN_NAVIGATION_MENU=_;E.UPDATE_COUNTER=e;E.UPDATE_MENU_SWITCH=n
return E;
});
//# sourceMappingURL=LayoutEventBuses_ieql242w.js.map
