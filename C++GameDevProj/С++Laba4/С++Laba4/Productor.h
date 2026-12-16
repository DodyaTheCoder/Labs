#pragma once
#include<iostream>
#include<vector>
#include<span>
#include"Resource.h"

class Productor
{
protected:
	bool starving = true;
	int amount = 0;
public:
	virtual std::unique_ptr<Productor> clone() const = 0;
	virtual void Create(std::span<std::unique_ptr<Resource>> res) = 0;
	virtual ~Productor();
	virtual void eat(std::span<std::unique_ptr<Resource>> res) = 0;

	void IncreaseAmount(int num);

	int entitycost = 0;
	int isActive = false;
};

