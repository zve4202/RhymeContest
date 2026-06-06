define([],function(){
var n = {};"use strict";function i(){if(!OK.isClientFlagEnabled(OK.ClientFlag.MONEY_SAVE_V2)){window.require(["OK/banners/moneySave"],function(e){e.onHooksReady()})}else{window.require(["OK/nativeHooksUtils"],function(e){e.EVENT_LOADED.emit()})}}n.nativeHooksReady=i
return n;
});
//# sourceMappingURL=NativeHooksReady_j5n3n3ga.js.map
