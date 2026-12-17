#pragma once
#include"Resource.h"

class Grain : public Resource
{
public:
	int GetValue() override;

	Grain();
};

