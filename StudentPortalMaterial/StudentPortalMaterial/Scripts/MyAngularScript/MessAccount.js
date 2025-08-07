app.controller("messController", function ($scope, myService) {
    $scope.mList = {};
    $scope.fList = {};
    $scope.val=true;
    $scope.LoadMess = function () {
        var Path = "/MyAccount/LoadMessAccount";
        var User = "";
        var getData = myService.UserLogin(User, Path);
        getData.then(function success(d) {
            $scope.mList = d.data;
        }, function error(d) {
            console.log(d.statusText);
        });
    }
    $scope.LoadMess();

    $scope.showD = function (sess, row) {

        var Path = "/MyAccount/MessFeeDeatilsF";
        var User = {
            text: sess
        };
        var getData = myService.UserLogin(User, Path);
        getData.then(function success(d) {
            $scope.fList[row] = d.data;
        }, function error(d) {
            console.log("Error in MeeFee showD Function");
        });
        
    }

});