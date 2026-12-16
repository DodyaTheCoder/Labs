#pragma once
#include"Resource.h"

class Egg : public Resource
{
public:
	int GetValue() override;
	int GetCount() override;

	Egg();
};

