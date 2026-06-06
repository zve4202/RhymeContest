define([],function(){
var a = {};"use strict";var n={};var r={};function t(e){return n.hasOwnProperty(e)}function c(e){return n[e]}function i(e){n[e]=new Promise(function(g){return r[e]=g})}function P(e){return r[e]}function o(e){delete n[e];delete r[e]}a.addPackagePromise=i;a.deallocatePackage=o;a.getPackagePromise=c;a.getPackageResolve=P;a.hasPackagePromise=t
return a;
});
//# sourceMappingURL=PackageRegistry_klpu9ibn.js.map
