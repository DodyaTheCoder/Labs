#pragma once
#include"Resource.h"

class Milk : public Resource
{
public:
	int GetValue() override;
	int GetCount() override;

	Milk();
};

