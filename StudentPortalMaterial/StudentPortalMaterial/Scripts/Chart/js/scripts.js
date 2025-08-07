'use strict';

var $j = jQuery.noConflict();

function convert(array)
{
    var map = {};
    for (var i = 0; i < array.length; i++)
    {
        var obj = array[i];
        obj.children = [];

        map[obj.id] = obj;

        var parent = obj.pid || '-';
        if (!map[parent])
        {
            map[parent] = {
                children: []
            };
        }
        map[parent].children.push(obj);
    }

    return map['-'].children;

}
function LoadHierarchy(idata)
{

    var mydata = "{text:" + JSON.stringify(idata) + "}";
    $.ajax({
        type: 'POST',
        url: "/MyAccount/LoadHierarchy",
        data: mydata,
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',

        success: function (Result)
        {
            $('#chart-container').empty();
            var ds = convert(Result);
            DrawChart(ds[0]);

        },
        error: function (Result)
        {
            alert("Error During Session Load");
        }
    });

    return false;
}

$j(document).ready(function ()
{
    document.getElementById("orgmain").style.width = (document.getElementById("mainbody").offsetWidth - 50 + 'px');

    LoadHierarchy("Academic");




});



function DrawChart(ds)
{
    var datascource = ds;    
    $j('#chart-container').orgchart({
        'collapsed':false,
        'data': datascource,
        'depth': 10,
        'nodeTitle': 'name',
        'nodeContent': 'title',
        'nodeID': 'id',
        'createNode': function ($node, data)
        {
            var nodePrompt = $j('<i >', {
                'class': 'fa fa-info-circle second-menu-icon',
                click: function ()
                {
                    $j(this).siblings('.second-menu').toggle();
                }
            });
            var secondMenu = '<div class="second-menu" title="'+data.email+'"><img class="avatar" src="' + data.img + '"></div>';
            $node.append(nodePrompt).append(secondMenu);            
        }
    });
    $j('#orgmain').scrollLeft(document.getElementById('orgmain').offsetWidth/2);
    
}
