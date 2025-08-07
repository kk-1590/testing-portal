app.directive("matchPassword", function () {
    return {
        require: "ngModel",
        scope: {
            otherModelValue: "=matchPassword"
        },
        link: function (scope, element, attributes, ngModel) {

            ngModel.$validators.matchPassword = function (modelValue) {
                return modelValue == scope.otherModelValue;
            };

            scope.$watch("otherModelValue", function () {
                ngModel.$validate();
            });
        }
    };
});
app.controller("myController", function ($scope, myService) {

    $scope.chnagePass = function () {
        var ChangePass = {
            userid: "",
            oldpass: $scope.oldpass,
            newpass: $scope.password,
            conpass: $scope.confirm_password,
        };
        var Path = "/Home/ChangePasswordFn";
        var getData = myService.UserLogin(ChangePass, Path);
        getData.then(function (d) {
            if (d.data.toString().indexOf("success:") != -1) {
                //alert("Your Password Change Successfully.");
                swal({
                    title: "Success",
                    text: "Your Password Change Successfully.",
                    icon: "success",
                })
                 .then((willDelete) => {
                     if (willDelete) {
                         window.location = d.data.toString().replace("success:", "");
                     }
                 });
            }
            else {
                $("#alt").show();
                $scope.altMsg = d.data;
                //alert(d.data);
            }
        });
    }

})