app.controller("bookMeetCtrl", function ($scope, myService) {
    $scope.loadR = function () {
        $scope.book = [];
        var Path = "/MyAccount/GetMeetingDetails";
        var noP = "";
        var feeSp = myService.UserLogin(noP, Path);
        feeSp.then(function (d) {
            $scope.book = d.data;
        });
    },
   $scope.loadR(),
    $scope.delBook = function (st, ac, id, refid) {

        if (confirm('Are You Sure To Cancel This Meeting ?')) {
            var v = prompt('Please Specify Reason of Cancelling This Meeting?');
            if (v != null) {
                if (v.length > 0) {
                    // v.toString().trim();
                    var user = { text: st + "#" + ac + "#" + id + "#" + refid + "#" + v.toString().trim() }
                    var Path = "/MyAccount/DeleteMeeting";
                    var getData = myService.UserLogin(user, Path);
                    getData.then(function (d) {
                        if (d.data.toString().indexOf("Sorry") != -1) {
                            swal("Alert", d.data);
                        }
                        else {
                            swal("Success", d.data, "success");
                            $scope.loadR();
                        }
                    });
                }
                else {
                    alert('Please Specify Reason of Cancelling This Meeting?');
                    return false;
                }
            }
        }
        return false;

    },
   $scope.transfer = function () {
       var user = "";
       var Path = "/MyAccount/BookMeetPopup";
       var getData = myService.UserLogin(user, Path);
       getData.then(function (d) {
           if (d.data.toString().indexOf("Ok:") != -1) {
               openMyPayPopUp(d.data.replace("Ok:", ""), 0, 0);
           }
           else {
               swal("Alert", d.data);
               return false;
           }
       });
   }
});