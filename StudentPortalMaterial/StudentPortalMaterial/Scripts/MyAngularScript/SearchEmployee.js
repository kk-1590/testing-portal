app.controller("searchEmpCntrl", function ($scope, myService) {
    $scope.Dept = [];
    $scope.Emp = [];
    $scope.valid = true;
    $scope.LoadDepartment = function () {
        var Path = "/Home/GetDepartment";
        var noP = "";
        var getData = myService.UserLogin(noP, Path);
        getData.then(function success(d) {
            $scope.Dept = d.data;
        }, function error(d) {
            console.log("Error in SearchEmployee -> LoadDepartment Function");
        });
    }
    $scope.Name = "";
    $scope.Department = "";
    $scope.SearchEmp = function ()
    {
        $scope.Emp = [];
        if ($scope.Name == "" && $scope.Department == "")
        {
            alert("Please Select At Least One Search Parameter");
            return false;
        }
        if ($scope.Name != "")
        {
            if ($scope.Name.length < 3)
            {
                alert("Please Enter At Least 3 Charecter Of Employee Name For Searching");
                return false;
            }
        }
        var Path = "/Home/SearchEmployee";
        var noP = {
            Text: $scope.Name,
            Value: $scope.Department
        };
        var getData = myService.UserLogin(noP, Path);
        getData.then(function success(d) {
            $scope.Emp = d.data;
        }, function error(d) {
            console.log("Error in SearchEmployee -> SearchEmp Function");
        });
    }
    $scope.LoadDepartment();
});