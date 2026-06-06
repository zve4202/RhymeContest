define([],function(){
var t = {};"use strict";var o=function(r,e){var n=r.getAttribute(e);if(n!=null){try{return JSON.parse(n)}catch(a){return null}}return null};var u=function(r,e){var n=r.getItem(e);if(n!=null){try{return JSON.parse(n)}catch(a){return null}}return null};t.parseJsonConf=o;t.parseStorageJsonConf=u
return t;
});
//# sourceMappingURL=parseJsonConf_gbyv7krd.js.map
