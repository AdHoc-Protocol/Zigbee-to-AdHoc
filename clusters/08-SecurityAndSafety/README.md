# ZCL 08-SecurityAndSafety

ZCL chapter 8: the clusters of an intruder alarm system (IAS): the zones that detect (IAS Zone), the
ancillary control equipment that arms and disarms (IAS ACE) and the warning devices, sirens and strobes
(IAS WD). The control and indicating equipment (CIE) is the client of IAS Zone and IAS WD and the server of
IAS ACE.

Every cluster here is a project with two hosts: `<Cluster>Client` declares the commands the server side
receives (the client-to-server direction of ZCL), `<Cluster>Server` the commands it sends, with the cluster
identifier, the attribute identifiers and the value sets.

Clusters: `IasZone`, `IasAce`, `IasWd`
