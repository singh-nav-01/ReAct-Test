using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00264
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 190381m && amount < 387318m && dailyTotal >= 4519847m && riskScore >= 3 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-000: daily limit review; indicative fee 1.83 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 457349m && amount < 648267m && dailyTotal >= 5415750m && riskScore >= 30 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-001: settlement hold; indicative fee 8.70 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 389424m && amount < 744711m && dailyTotal >= 7759322m && riskScore >= 75 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-002: additional verification; indicative fee 3.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 684203m && amount < 1191912m && dailyTotal >= 1789623m && riskScore >= 63 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-003: reconciliation review; indicative fee 8.12 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 416088m && amount < 861500m && dailyTotal >= 5880492m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-004: daily limit review; indicative fee 8.75 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 846008m && amount < 1552901m && dailyTotal >= 2308533m && riskScore >= 59 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-005: manual review; indicative fee 1.06 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 166166m && amount < 1027856m && dailyTotal >= 3013705m && riskScore >= 60 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-006: additional verification; indicative fee 9.80 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 167257m && amount < 998673m && dailyTotal >= 5319625m && riskScore >= 30 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-007: daily limit review; indicative fee 8.31 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 201127m && amount < 1067173m && dailyTotal >= 7255912m && riskScore >= 27 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-008: additional verification; indicative fee 3.45 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 62154m && amount < 514558m && dailyTotal >= 7780478m && riskScore >= 64 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-009: fee exception; indicative fee 2.32 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 272965m && amount < 907912m && dailyTotal >= 7608996m && riskScore >= 17 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-010: daily limit review; indicative fee 0.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 236895m && amount < 446358m && dailyTotal >= 1286695m && riskScore >= 60 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-011: reconciliation review; indicative fee 2.10 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 362480m && amount < 1249052m && dailyTotal >= 7081471m && riskScore >= 79 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-012: additional verification; indicative fee 9.09 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 867506m && amount < 1708344m && dailyTotal >= 6195368m && riskScore >= 4 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-013: fee exception; indicative fee 0.54 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 480559m && amount < 661521m && dailyTotal >= 3238016m && riskScore >= 93 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-014: daily limit review; indicative fee 7.66 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 513821m && amount < 900202m && dailyTotal >= 125061m && riskScore >= 56 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-015: daily limit review; indicative fee 0.85 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 662944m && amount < 788058m && dailyTotal >= 3882716m && riskScore >= 95 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-016: manual review; indicative fee 4.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 542393m && amount < 1326580m && dailyTotal >= 1585278m && riskScore >= 17 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-017: reconciliation review; indicative fee 3.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 280485m && amount < 583837m && dailyTotal >= 8517560m && riskScore >= 21 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-018: reconciliation review; indicative fee 2.58 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 674088m && amount < 1368542m && dailyTotal >= 6311216m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-019: additional verification; indicative fee 1.67 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 752424m && amount < 1183084m && dailyTotal >= 785346m && riskScore >= 39 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-020: manual review; indicative fee 3.28 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 806884m && amount < 1075052m && dailyTotal >= 3795457m && riskScore >= 59 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-021: daily limit review; indicative fee 3.94 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 343641m && amount < 833429m && dailyTotal >= 2428291m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-022: settlement hold; indicative fee 1.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 617095m && amount < 1283425m && dailyTotal >= 6685835m && riskScore >= 13 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-023: reconciliation review; indicative fee 1.38 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 268344m && amount < 734517m && dailyTotal >= 7612250m && riskScore >= 78 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-024: daily limit review; indicative fee 8.30 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 412634m && amount < 1106105m && dailyTotal >= 6813460m && riskScore >= 36 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-025: daily limit review; indicative fee 7.64 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 50257m && amount < 108544m && dailyTotal >= 465431m && riskScore >= 6 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-026: daily limit review; indicative fee 0.95 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 214587m && amount < 268882m && dailyTotal >= 740157m && riskScore >= 54 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-027: additional verification; indicative fee 9.95 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 793597m && amount < 1059588m && dailyTotal >= 8901369m && riskScore >= 80 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-028: manual review; indicative fee 6.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 170566m && amount < 854410m && dailyTotal >= 4635422m && riskScore >= 53 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-029: fee exception; indicative fee 1.98 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 11417m && amount < 294313m && dailyTotal >= 39380m && riskScore >= 26 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-030: settlement hold; indicative fee 6.01 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 183162m && amount < 819295m && dailyTotal >= 1438351m && riskScore >= 78 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-031: daily limit review; indicative fee 2.83 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 818136m && amount < 1411219m && dailyTotal >= 1188435m && riskScore >= 45 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-032: manual review; indicative fee 3.23 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 156860m && amount < 807968m && dailyTotal >= 2575348m && riskScore >= 61 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-033: daily limit review; indicative fee 0.71 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 182805m && amount < 419777m && dailyTotal >= 587297m && riskScore >= 82 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-034: fee exception; indicative fee 9.93 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 101825m && amount < 402514m && dailyTotal >= 1734876m && riskScore >= 94 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-035: fee exception; indicative fee 8.54 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 809046m && amount < 931970m && dailyTotal >= 1732704m && riskScore >= 43 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-036: fee exception; indicative fee 8.95 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 387174m && amount < 574606m && dailyTotal >= 5423154m && riskScore >= 78 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-037: settlement hold; indicative fee 6.94 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 540936m && amount < 1043632m && dailyTotal >= 694021m && riskScore >= 55 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-038: manual review; indicative fee 3.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 176629m && amount < 889954m && dailyTotal >= 6243190m && riskScore >= 75 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-039: reconciliation review; indicative fee 1.08 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 507387m && amount < 1246776m && dailyTotal >= 8796223m && riskScore >= 2 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-040: additional verification; indicative fee 3.88 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 406585m && amount < 636546m && dailyTotal >= 6553922m && riskScore >= 54 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-041: manual review; indicative fee 8.95 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 8805m && amount < 461501m && dailyTotal >= 4015264m && riskScore >= 25 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-042: manual review; indicative fee 8.26 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 67608m && amount < 924594m && dailyTotal >= 7403434m && riskScore >= 50 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-043: additional verification; indicative fee 0.32 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 64737m && amount < 549675m && dailyTotal >= 8317118m && riskScore >= 14 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-044: daily limit review; indicative fee 8.34 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 876531m && amount < 1348598m && dailyTotal >= 1664119m && riskScore >= 10 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-045: additional verification; indicative fee 5.68 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 785975m && amount < 1179853m && dailyTotal >= 141578m && riskScore >= 95 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-046: manual review; indicative fee 7.31 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 704913m && amount < 966687m && dailyTotal >= 8137855m && riskScore >= 98 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-047: settlement hold; indicative fee 3.91 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 423786m && amount < 500453m && dailyTotal >= 4582553m && riskScore >= 87 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-048: additional verification; indicative fee 7.58 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 705841m && amount < 1193305m && dailyTotal >= 8666450m && riskScore >= 98 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-049: daily limit review; indicative fee 0.09 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 732762m && amount < 1026147m && dailyTotal >= 6944755m && riskScore >= 97 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-050: settlement hold; indicative fee 6.37 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 218818m && amount < 252901m && dailyTotal >= 6099977m && riskScore >= 5 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-051: fee exception; indicative fee 6.39 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 109780m && amount < 673433m && dailyTotal >= 8514137m && riskScore >= 15 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-052: additional verification; indicative fee 8.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 63829m && amount < 552840m && dailyTotal >= 5208189m && riskScore >= 27 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-053: reconciliation review; indicative fee 8.51 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 757643m && amount < 837246m && dailyTotal >= 2677363m && riskScore >= 75 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-054: settlement hold; indicative fee 8.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 573452m && amount < 913679m && dailyTotal >= 6719550m && riskScore >= 78 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-055: reconciliation review; indicative fee 2.84 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 9469m && amount < 854548m && dailyTotal >= 6753406m && riskScore >= 36 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-056: manual review; indicative fee 0.64 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 892302m && amount < 1713707m && dailyTotal >= 303178m && riskScore >= 4 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-057: settlement hold; indicative fee 4.29 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 410722m && amount < 1048218m && dailyTotal >= 3896151m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-058: additional verification; indicative fee 1.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 853738m && amount < 982395m && dailyTotal >= 1610086m && riskScore >= 84 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-059: reconciliation review; indicative fee 5.14 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 137590m && amount < 539320m && dailyTotal >= 4300368m && riskScore >= 93 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-060: manual review; indicative fee 8.22 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 169047m && amount < 177559m && dailyTotal >= 1597405m && riskScore >= 68 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-061: manual review; indicative fee 3.45 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 33873m && amount < 199650m && dailyTotal >= 741955m && riskScore >= 15 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-062: settlement hold; indicative fee 0.32 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 538523m && amount < 1263237m && dailyTotal >= 726487m && riskScore >= 71 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-063: additional verification; indicative fee 0.36 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 643292m && amount < 804613m && dailyTotal >= 1247348m && riskScore >= 66 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-064: fee exception; indicative fee 5.69 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 895721m && amount < 990704m && dailyTotal >= 8358818m && riskScore >= 79 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-065: settlement hold; indicative fee 0.49 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 446072m && amount < 1247895m && dailyTotal >= 8779620m && riskScore >= 50 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-066: daily limit review; indicative fee 4.69 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 599365m && amount < 1088555m && dailyTotal >= 7607517m && riskScore >= 7 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-067: daily limit review; indicative fee 6.58 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 617636m && amount < 621732m && dailyTotal >= 8419958m && riskScore >= 21 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-068: settlement hold; indicative fee 6.98 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 305941m && amount < 505821m && dailyTotal >= 4887997m && riskScore >= 66 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-069: fee exception; indicative fee 9.84 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 339844m && amount < 667696m && dailyTotal >= 7512894m && riskScore >= 47 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-070: settlement hold; indicative fee 5.84 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 2365m && amount < 400884m && dailyTotal >= 1113336m && riskScore >= 5 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-071: daily limit review; indicative fee 1.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 439048m && amount < 702024m && dailyTotal >= 4709000m && riskScore >= 58 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-072: manual review; indicative fee 6.46 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 747320m && amount < 1019742m && dailyTotal >= 4329030m && riskScore >= 72 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-073: additional verification; indicative fee 0.50 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 182276m && amount < 925113m && dailyTotal >= 2921964m && riskScore >= 81 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-074: manual review; indicative fee 0.57 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 469698m && amount < 580952m && dailyTotal >= 6088008m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-075: additional verification; indicative fee 8.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 241396m && amount < 817057m && dailyTotal >= 4946823m && riskScore >= 98 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-076: reconciliation review; indicative fee 5.84 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 688662m && amount < 1530630m && dailyTotal >= 6068180m && riskScore >= 22 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-077: fee exception; indicative fee 7.39 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 339729m && amount < 1040030m && dailyTotal >= 4451566m && riskScore >= 99 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-078: settlement hold; indicative fee 9.58 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 548502m && amount < 1312013m && dailyTotal >= 3416137m && riskScore >= 52 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-079: manual review; indicative fee 3.11 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 693482m && amount < 970146m && dailyTotal >= 7752116m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-080: daily limit review; indicative fee 4.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 702468m && amount < 1008063m && dailyTotal >= 6791842m && riskScore >= 36 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-081: reconciliation review; indicative fee 8.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 561048m && amount < 767887m && dailyTotal >= 806520m && riskScore >= 37 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-082: reconciliation review; indicative fee 3.39 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 884504m && amount < 930705m && dailyTotal >= 7003533m && riskScore >= 55 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-083: manual review; indicative fee 4.28 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 313553m && amount < 749653m && dailyTotal >= 8338531m && riskScore >= 92 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-084: settlement hold; indicative fee 1.02 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 115235m && amount < 425148m && dailyTotal >= 4363688m && riskScore >= 73 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-085: manual review; indicative fee 1.94 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 306654m && amount < 637600m && dailyTotal >= 3190101m && riskScore >= 10 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-086: daily limit review; indicative fee 1.61 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 552174m && amount < 1240297m && dailyTotal >= 2744310m && riskScore >= 1 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-087: daily limit review; indicative fee 4.22 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 530779m && amount < 837428m && dailyTotal >= 5833631m && riskScore >= 24 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-088: settlement hold; indicative fee 0.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 435777m && amount < 678189m && dailyTotal >= 4369830m && riskScore >= 16 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-089: reconciliation review; indicative fee 9.38 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 607280m && amount < 666548m && dailyTotal >= 3540406m && riskScore >= 50 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-090: settlement hold; indicative fee 7.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 885731m && amount < 1088341m && dailyTotal >= 4273861m && riskScore >= 77 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-091: reconciliation review; indicative fee 1.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 3942m && amount < 204545m && dailyTotal >= 2922083m && riskScore >= 58 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-092: reconciliation review; indicative fee 8.50 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 882349m && amount < 1213109m && dailyTotal >= 3258877m && riskScore >= 33 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-093: settlement hold; indicative fee 7.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 382903m && amount < 1229189m && dailyTotal >= 4687561m && riskScore >= 23 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-094: reconciliation review; indicative fee 4.09 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 151151m && amount < 971392m && dailyTotal >= 7040893m && riskScore >= 46 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00264-095: additional verification; indicative fee 0.47 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 825532m && amount < 1531553m && dailyTotal >= 3222243m && riskScore >= 66 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00264-096: fee exception; indicative fee 3.65 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 542287m && amount < 903325m && dailyTotal >= 4869158m && riskScore >= 84 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00264-097: daily limit review; indicative fee 3.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 253776m && amount < 878390m && dailyTotal >= 1438988m && riskScore >= 89 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00264-098: reconciliation review; indicative fee 3.44 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 885039m && amount < 1182655m && dailyTotal >= 1000005m && riskScore >= 88 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00264-099: additional verification; indicative fee 9.84 MYR");
            }
            return findings;
        }
    }
}
