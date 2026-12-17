#pragma once
#include<string>

class Resource
{
protected:
	int amount = 0;
	int count = 0;
	int cost = 0;
	float Priced = 0.0f;
	std::string name;
public:
	virtual int GetValue() = 0;
	virtual int GetCount();
	void Change(int amount);
	int GetCost();
	std::string GetName();
	virtual ~Resource();
};

