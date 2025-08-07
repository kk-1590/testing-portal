app.controller("otherexamCntrl", function ($scope, myService) {
    $scope.valid = true;
    $scope.hs = false;
    $scope.Exam = [];
    $scope.subExam = "";
    
    $scope.LoadExam = function () {
        var Path = "/Home/GetExamName";
        var noP = "";
        var getData = myService.UserLogin(noP, Path);
        getData.then(function success(d) {
            $scope.Exam = d.data;
        }, function error(d) {
            console.log("Error in OtherExam -> LoadExam Function");
        });
    }
    $scope.LoadExam();
    $scope.TypeCH = function () {
        $scope.subExam = $scope.Exam[$scope.Data.ExamType].Value;
    }
    $scope.FileUploadToServer = function (id, dbId) {
        var fileUpload = $("#" + id).get(0);
        var files = fileUpload.files;
        var test = new FormData();
        for (var i = 0; i < files.length; i++) {
            test.append(files[i].name, files[i]);
        }

        $.ajax({
            url: '/ImageUpload.ashx?type=Achievements-' + dbId,
            type: 'POST',
            data: test,
            contentType: false,
            processData: false,
            success: function (result) {
            },
            error: function (err) {
                alert(err.statusText);
            }
        });
    }
    $scope.submitMe = function () {
        $scope.Data.ExamType = $scope.Exam[$scope.Data.ExamType].Text;
        $scope.Data.ExamDate = $("#ExamDate").val();
        $scope.Data.ResultDeclaredDate = $("#ResultDeclaredDate").val();
        if ($scope.Data.ExamType == '' || $scope.Data.ExamType == undefined)
        {
            swal("Alert", "Please Select Examination/Event Type");
            return;
        }
        if ($scope.Data.ResultSt == 'Declared')
        {
            if (parseInt($scope.Data.Percentage) == 0 || $scope.Data.Percentage == undefined || $scope.Data.Percentage=='')
            {
                swal("Alert", "Please Enter Valid Percentage");
                return;
            }
            if (parseInt($scope.Data.Rank) == 0 || $scope.Data.Rank == undefined || $scope.Data.Rank == '')
            {
                swal("Alert", "Please Enter Valid Rank");
                return;
            }
            if ($('#File1').val() == '')
            {
                swal('Please Upload Related Document().pdf');
                return;
            }
        }
        swal({
            title: "Are You Sure To Submit ?",
            text: "",
            icon: "warning",
            buttons: true,
            dangerMode: true,
        })
       .then((willDelete) => {
           if (willDelete) {
               var P2 = $scope.Data;
               var Path = "/Home/SubmitExam";
               var getData3 = myService.UserLogin(P2, Path);
               getData3.then(function success(d) {
                   if (d.data.toString().indexOf("Successfully") != -1) {
                       if ($scope.Data.ResultSt == "Declared") {

                           $scope.FileUploadToServer("File1", d.data.split('#')[1]);
                       }
                       swal("Success", d.data.split('#')[0], "success");
                       $scope.Data = {};
                       $("#ResultDeclaredDate").val("");
                       $("#ExamDate").val("");
                       LoadExamDetails();
                   } else {
                       swal(d.data);
                   }
               }, function error(d) {
                   console.log("Error in OtherExam -> submitMe Function");
               });
           }
       });
    }
    $scope.Elist = [];
    function LoadExamDetails() {
        var Path = "/Home/GetOtherExamDetails";
        var noP = "";
        var getData = myService.UserLogin(noP, Path);
        getData.then(function success(d) {
            $scope.Elist = d.data;
        }, function error(d) {
            console.log("Error in OtherExam -> LoadExamDetails Function");
        });
    }
    LoadExamDetails();
    $scope.update = function (st, row) {
        $scope.r = row;
        if (st === "Declared") {
            $scope.hs = true;
            $scope.modalCal = $scope.Elist[row].ResultDeclaredDate;
            $scope.modalP = parseFloat($scope.Elist[row].Percentage);
            $scope.modalR = parseFloat($scope.Elist[row].Rank);
        } else {
            $scope.modalCal = "";
            $scope.modalP = "";
            $scope.modalR = "";
            $scope.hs = false;
        }
        //alert(st+"/"+row);
    }
    $scope.ModalSubmit = function ()
    {
        if (parseInt($scope.modalP) == 0 || $scope.modalP == '' || $scope.modalP == undefined)
        {
            swal("Alert", "Please Enter Valid Percentage");
            return;
        }
        if (parseInt($scope.modalR) == 0 || $scope.modalR == '' || $scope.modalR==undefined)
        {
            swal("Alert", "Please Enter Valid Rank");
            return;
        }
        if ($('#File2').val() == '' )
        {
            swal('Please Upload Related Document().pdf');
            return;
        }
        swal({
            title: "Are You Sure To Update ?",
            text: "",
            icon: "warning",
            buttons: true,
            dangerMode: true,
        })
         .then((willDelete) => {
             if (willDelete) {
                 var P2 = {
                     ResultDeclaredDate: $("#modalCal").val(),
                     Percentage: $scope.modalP,
                     Rank: $scope.modalR,
                     Id: $scope.Elist[$scope.r].Id
                 };
                 var Path = "/Home/UpdateOtherExamDetails";
                 var getData3 = myService.UserLogin(P2, Path);
                 getData3.then(function success(d) {
                     if (d.data.toString().indexOf("Successfully") != -1) {
                         $scope.FileUploadToServer("File2", $scope.Elist[$scope.r].Id);
                         swal("Success", d.data, "success");
                         $("#closeM").click();
                         LoadExamDetails();
                     } else {
                         swal("Alert", d.data);
                     }
                 }, function error(d) {
                     console.log("Error in OtherExam -> ModalSubmit Function");
                 });
             }
         });
    }
    $scope.openP = function (stId) {
        openMyPayPopUp(stId, 800, 400);
    }
});