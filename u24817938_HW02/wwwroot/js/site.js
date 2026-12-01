// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
//This is for the Fund a meal view
//Progress bar 
//Create function to update progress bar

// https://www.w3schools.com/js/tryit.asp?filename=tryjs_whereto_url
function updateProgressBar (progressBar, value){
	 

	//Code for progress bar https://www.youtube.com/watch?v=kjhsS4lNZ9o 8:34 / 13:19
	value = Math.round(value);
	progressBar. querySelecctor(".progress_fill").style.width =  `${value}%`;
	progressBar. querySelecctor(".progress_text").textContent =  `${value}%`;
}
//Reset forms 
//This function will reset the form to default values-->
//Reference: https://www.w3schools.com/js/tryit.asp?filename=tryjs_form_reset-->
//tested in VS code-->
function resetFunction(){
		document.getElementById("ListngForm").reset();
	}

function resetFunction(){
		document.getElementById("PostSurplusForm").reset();
	}

function resetFunction(){
		document.getElementById("FundAMealForm").reset();
	}





