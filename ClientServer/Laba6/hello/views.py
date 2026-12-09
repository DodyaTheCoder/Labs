from django.shortcuts import render

from django.shortcuts import render



def index(request):
  return render(request, 'index.html')


def show_greeting(request):
  context = {'greeting': 'Hello World!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!'}
  return render(request, 'index.html', context)
