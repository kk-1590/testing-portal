app.controller("traning", function ($scope, myService, $route)
{
    $scope.Domain = [];
    $scope.fileName = "NA";
    $scope.emailFormat = /^[a-z]+[a-z0-9._]+@[a-z]+\.[a-z.]{2,5}$/;
    $scope.ph_numbr = /^\+?\d{10}$/;
    $scope.LoadDomain = function ()
    {
        var Path = "/Home/GetDomain";
        var noP = "";
        var feeDo = myService.UserLogin(noP, Path);
        feeDo.then(function (d)
        {
            $scope.Domain = d.data;
        });
    }
    $scope.LoadDomain();
    $scope.submitDetails = function ()
    {
        
        if ($("#txt_projectTitle").val() == "")
        {
            sweetAlert("Alert", "Please Enter Project Title");
            $("#txt_projectTitle").focus();
            return false;
        }
        if ($scope.dd_companyDomain == "" || $scope.dd_companyDomain==undefined)
        {
            sweetAlert("Alert", "Please Select Company Domain");
            return false;
        }
        if ($("#myfrom").val() == "")
        {
            sweetAlert("Alert", "Please Select Traning Period");
            $("#myfrom").focus();
            return false;
        }
        if ($("#txt_companyName").val() == "")
        {
            sweetAlert("Alert", "Please Enter Company Name");
            $("#txt_companyName").focus();
            return false;
        }
        if ($("#txt_companyAdd").val() == "")
        {
            sweetAlert("Alert", "Please Enter Company Address");
            $("#txt_companyAdd").focus();
            return false;
        }
        if ($("#txt_ContactPerson").val() == "")
        {
            sweetAlert("Alert", "Please Enter Contact Person Name Of Company");
            $("#txt_ContactPerson").focus();
            return false;
        }
        if ($("#txt_contactEmail").val() == "")
        {
            sweetAlert("Alert", "Please Enter Contact Email Of Company");
            $("#txt_contactEmail").focus();
            return false;
        }
        if ($("#cmpContact").val() == "")
        {
            sweetAlert("Alert", "Please Enter Contact Number Of Company");
            $("#cmpContact").focus();
            return false;
        }

        if ($('#postedFile').get(0).files.length === 0)
        {
            sweetAlert("Alert", "Attach Letter Scan Copy(.pdf)");
            return false;
        }

        swal({
            title: "Are You Sure To Submit Industrial Traning Details ?",
            text: "",
            icon: "warning",
            buttons: true,
            dangerMode: true,
        })
       .then((willDelete) =>
       {
           if (willDelete)
           {
               $("#load").show();


               var Path = "/Home/SubmitIndustrialTraningDetails";
               var User1 = {
                   ProjectTitle: $scope.txt_projectTitle,
                   CompanyDomain: $scope.dd_companyDomain,
                   TFrom: $("#myfrom").val(),
                   TTo: $("#myto").val(),
                   CompanyName: $("#txt_companyName").val(),
                   CompanyAddress: $("#txt_companyAdd").val(),
                   ContactPerson: $("#txt_ContactPerson").val(),
                   ContactEmail: $("#txt_contactEmail").val(),
                   ContactNumber: $("#cmpContact").val()
               };
               var reg = myService.UserLogin(User1, Path);
               reg.then(function (d)
               {
                   
                   FileUploadToServer();
                   swal("Success", "Industrila Training Details Submitted Successfully", "success");
                   $scope.getAllDetails();
                   $("#load").hide();
                   $scope.txt_projectTitle="";
                   $scope.dd_companyDomain="";
                    $("#myfrom").val("");
                    $("#myto").val("");
                   $("#txt_companyName").val("");
                   $("#txt_companyAdd").val("");
                   $("#txt_ContactPerson").val("");
                   $("#txt_contactEmail").val("");
                   $("#cmpContact").val("");
                   setTimeout(function () { window.location.reload(); }, 2000);
               });
           }
       });
       
    }

    $scope.getAllDetails = function () {
        var Path = "/Home/IndustrialTraining";
        var User1 = {};
        var reg = myService.UserLogin(User1, Path);
        reg.then(function (d) {
            console.log(d);
        });
    }

    $scope.popup = function (url)
    {
        alert(url);
        openMyPayPopUp(url, 640, 480)
    }
    $scope.UploadDoc = function (id,FILEID)
    {
        if (FILEID== "")
        {
            alert("Please Upload Training Certificate");
            return;
        } if(confirm('Are You Sure To Upload This Certificate ?'))
        {
            FileUploadToServerDoc(id, FILEID);
        }
    }
    function FileUploadToServer()
    {
        $.ajax({
            url: '/ImageUpload.ashx?type=Registration',
            type: 'POST',
            data: new FormData($('form')[0]),
            cache: false,
            contentType: false,
            processData: false,
            success: function (file)
            {

                $('#postedFile').val("");
            }
        });
    }
    function FileUploadToServerDoc(id, FILEID) {
        //  var fileUpload = $("#" + FILEID);
        const fileUpload = document.getElementById(FILEID);
        var files = fileUpload.files;
        var test = new FormData();
        for (var i = 0; i < files.length; i++) {
            test.append(files[i].name, files[i]);
        }
        $.ajax({
            url: "/ImageUpload.ashx?type=Registration$" +"UpdatedDoc$"+ id,
            type: 'POST',
            data: test,
            cache: false,
            contentType: false,
            processData: false,
            success: function (file) {
                $('#postedFile2').val("");
                alert("Training Certificate Uploaded Successfully");
                setTimeout(function () { window.location.reload(); }, 2000);
            } ,error: function(){
                alert("Sorry !! Some Problem Occured During Training Certificate Uploading");
            }
        });
    }

});

