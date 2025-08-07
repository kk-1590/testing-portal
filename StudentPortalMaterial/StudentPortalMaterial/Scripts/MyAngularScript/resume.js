app.controller("resumeCntrl", function ($scope, $http, myService) {
    $scope.r = [];
    $scope.LoadResume = function (loadType) {
        var User = {Text:loadType};
        var Path = "/MyAccount/LoadResumeDetails";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            $scope.r = d.data;
           
            $("#load").hide();
            
            $scope.rollno = $scope.r[0].RollNo;
            $scope.name = $scope.r[0].Name;
            $scope.fname = $scope.r[0].FName;
            $scope.dob = $scope.r[0].DOB;
            $scope.email = $scope.r[0].Email;
            $scope.marital = $scope.r[0].Marital;
            $scope.sex = $scope.r[0].Sex;
            $scope.contactNo =parseInt($scope.r[0].ContactNo);
            $scope.resContactNo =parseInt($scope.r[0].ResContactNo);
            $scope.perAddress = $scope.r[0].Address;
            $scope.pQualification =(parseInt($scope.r[0].PursuingQualifation)+1).toString();
            $scope.boardTenth = $scope.r[0].BoardTenth;
            $scope.schoolTenth = $scope.r[0].SchoolTenth;
            $scope.perTenth =parseFloat($scope.r[0].PerTenth);

            $scope.boardTwelev = $scope.r[0].BoardTwelev;
            $scope.schoolTwelev = $scope.r[0].SchoolTwelev;
            $scope.perTwelev =parseFloat($scope.r[0].PerTwelev);

            $scope.boardGraduation = $scope.r[0].BoardGra;
            $scope.schoolGraduation = $scope.r[0].SchoolGra;
            $scope.perGraduation =parseFloat($scope.r[0].PerGra);

            $scope.boardPGraduation = $scope.r[0].BoardPGra;
            $scope.schoolPGraduation = $scope.r[0].SchoolPGra;
            $scope.perPGraduation =parseFloat($scope.r[0].PerPGra);

            $scope.sInterest = $scope.r[0].SubjectInterest;
            $scope.language = $scope.r[0].TechnicalLenguage;
            $scope.achiveMent = $scope.r[0].Achivment;

            $scope.traningTitle = $scope.r[0].TraningTitle;
            $scope.projectUndertaken = $scope.r[0].ProjectUnderTaken;
            $scope.seminars = $scope.r[0].SEminal;
            
            $scope.forceDownload = function (url, fileName) {
                alert();
                var xhr = new XMLHttpRequest();
                xhr.open("GET", url, true);
                xhr.responseType = "blob";
                xhr.onload = function () {
                    var urlCreator = window.URL || window.webkitURL;
                    var imageUrl = urlCreator.createObjectURL(this.response);
                    var tag = document.createElement('a');
                    tag.href = imageUrl;
                    tag.download = fileName;
                    document.body.appendChild(tag);
                    tag.click();
                    document.body.removeChild(tag);
                }
                xhr.send();
            }
            if (loadType == "Refill")
            {
                swal("Success", 'Your Resume Refilled Successfully', "success");
            }
        });
    }
    $scope.LoadResume("Updated");
    
    $scope.Submit = function () {
        
        if ($("#contactNo").val() == "") {
            swal("Alert", "Please Enter Contact Number");
            return false;
        } if ($("#resContactNo").val() == "") {
            swal("Alert", "Please Enter Resident Contact Number");
            return false;
        } if ($("#sInerest").val() == "") {
            swal("Alert", "Please Enter Subjects Of Interest ");
            return false;
        }
        

        var User = {
            ContactNo: $scope.contactNo,
            ResContactNo: $scope.resContactNo,
            Marital: $scope.marital,
            SubjectInterest:$scope.sInterest,
            TechnicalLenguage:$scope.language,
            Achivment:$scope.achiveMent,
            TraningTitle:$scope.traningTitle,
            ProjectUnderTaken:$scope.projectUndertaken,
            SEminal: $scope.seminars,
            Name: $scope.name,
            FName: $scope.fname,
            RollNo: $scope.rollno,
            DOB: $scope.dob,
            Sex: $scope.sex,
            Marital: $scope.marital,
            Email: $scope.email,
            Address: $scope.perAddress,
            BoardTenth:$scope.boardTenth,
            SchoolTenth:$scope.schoolTenth,
            PerTenth:$scope.perTenth,
            BoardTwelev:$scope.boardTwelev,
            SchoolTwelev:$scope.schoolTwelev,
            PerTwelev:$scope.perTwelev,
            BoardGra:$scope.boardGraduation,
            SchoolGra:$scope.schoolGraduation,
            PerGra:$scope.perGraduation,
            BoardPGra:$scope.boardPGraduation,
            SchoolPGra: $scope.schoolPGraduation,
            PerPGra: $scope.perPGraduation,
            Course: $scope.r[0].Course,
            PursuingQualifation: $('#pQualification').find('option:selected').text()

        };
        var Path = "/MyAccount/SubmiResume";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            if (d.data.toString().indexOf("Error") == -1) {
                $scope.LoadResume("Updated");
                swal("Success", d.data, "success");
            }
            else {
                swal("Alert", d.data);
            }
        });
    }
    $scope.checkQU = function () {
        if (parseInt($scope.r[0].PursuingQualifation) == 2) {
            if ($.trim($("#boardTwelev").val()) == "") {
                swal("Alert", "Please Enter Twelve Board ");
                return false;
            }
            if ($.trim($("#schoolTwelev").val()) == "") {
                swal("Alert", "Please Enter Twelve School ");
                return false;
            }
            if ($.trim($("#perTwelev").val()) == "") {
                swal("Alert", "Please Enter Twelve %Age ");
                return false;
            }
            if ($scope.perTwelev != "") {
                if (parseInt($scope.perTwelev) < 33 || parseInt($scope.perTwelev) > 100) {
                    $scope.perTwelev = "";
                    swal("Alert", "Please Enter Valid Twelve %Age And It Should Be > 33 And <= 100... ");
                    return false;
                }
            }
        }
        if (parseInt($scope.r[0].PursuingQualifation) == 3) {
            $scope.boardGraduation = "GLA University";
            if ($.trim($("#boardGraduation").val()) == "") {
                swal("Alert", "Please Enter Graduation Board ");
                return false;
            }
            if ($.trim($("#schoolGraduation").val()) == "") {
                swal("Alert", "Please Enter Graduation School ");
                return false;
            }
            if ($.trim($("#perGraduation").val())== "") {
                swal("Alert", "Please Enter Graduation %Age ");
                return false;
            }
            if ($scope.perGraduation != "") {
                if (parseInt($scope.perGraduation) < 33 || parseInt($scope.perGraduation) > 100) {
                    $scope.perGraduation = "";
                    swal("Alert", "Please Enter Valid Graduation %Age And It Should Be > 33 And <= 100... ");
                    return false;
                }
            }
        }
        if (parseInt($scope.r[0].PursuingQualifation) == 4) {
            if ($.trim($("#boardPGraduation").val()) == "") {
                swal("Alert", "Please Enter Post Graduation Board ");
                return false;
            }
            if ($.trim($("#schoolPGraduation").val()) == "") {
                swal("Alert", "Please Enter Post Graduation School ");
                return false;
            }
            if ($.trim($("#perPGraduation").val()) == "") {
                swal("Alert", "Please Enter Post Graduation %Age ");
                return false;
            }
            if ($scope.perPGraduation != "") {
                if (parseInt($scope.perPGraduation) < 33 || parseInt($scope.perPGraduation) > 100) {
                    $scope.perPGraduation = "";
                    swal("Alert", "Please Enter Valid Post Graduation %Age And It Should Be > 33 And <= 100... ");
                    return false;
                }
            }
        }
    }
    $scope.Refill = function ()
    {
        $scope.LoadResume("Refill");
    }
});