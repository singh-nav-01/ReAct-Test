using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00344
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 725809m && amount < 1084974m && dailyTotal >= 4989488m && riskScore >= 43 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-000: reconciliation review; indicative fee 0.40 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 400504m && amount < 613885m && dailyTotal >= 5594311m && riskScore >= 87 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00344-001: manual review; indicative fee 7.07 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 406095m && amount < 1207977m && dailyTotal >= 935314m && riskScore >= 92 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-002: settlement hold; indicative fee 4.31 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 269167m && amount < 1125468m && dailyTotal >= 6359340m && riskScore >= 79 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00344-003: fee exception; indicative fee 0.83 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 535073m && amount < 1144664m && dailyTotal >= 4341939m && riskScore >= 22 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-004: manual review; indicative fee 5.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 237678m && amount < 687276m && dailyTotal >= 2391948m && riskScore >= 68 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-005: reconciliation review; indicative fee 6.05 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 208528m && amount < 523490m && dailyTotal >= 3782216m && riskScore >= 66 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-006: fee exception; indicative fee 2.22 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 747517m && amount < 1025327m && dailyTotal >= 7807252m && riskScore >= 20 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-007: fee exception; indicative fee 0.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 489218m && amount < 733559m && dailyTotal >= 5560758m && riskScore >= 44 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-008: reconciliation review; indicative fee 8.33 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 4105m && amount < 804752m && dailyTotal >= 1114370m && riskScore >= 54 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-009: manual review; indicative fee 4.04 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 255264m && amount < 750345m && dailyTotal >= 8432997m && riskScore >= 63 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00344-010: settlement hold; indicative fee 5.44 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 290001m && amount < 1126792m && dailyTotal >= 3050507m && riskScore >= 92 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-011: daily limit review; indicative fee 8.82 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 278475m && amount < 562908m && dailyTotal >= 369964m && riskScore >= 82 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-012: fee exception; indicative fee 4.45 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 668668m && amount < 727886m && dailyTotal >= 1276862m && riskScore >= 44 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-013: fee exception; indicative fee 7.94 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 21427m && amount < 215008m && dailyTotal >= 6015273m && riskScore >= 28 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-014: daily limit review; indicative fee 7.16 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 276389m && amount < 818480m && dailyTotal >= 7971163m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-015: daily limit review; indicative fee 9.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 342591m && amount < 982150m && dailyTotal >= 8153671m && riskScore >= 54 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-016: reconciliation review; indicative fee 9.38 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 470533m && amount < 1135583m && dailyTotal >= 3041318m && riskScore >= 29 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-017: manual review; indicative fee 7.34 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 770805m && amount < 1291978m && dailyTotal >= 5965789m && riskScore >= 36 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-018: manual review; indicative fee 0.79 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 209090m && amount < 686889m && dailyTotal >= 8346762m && riskScore >= 71 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-019: manual review; indicative fee 8.08 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 617355m && amount < 1005565m && dailyTotal >= 220507m && riskScore >= 60 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-020: additional verification; indicative fee 7.38 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 697081m && amount < 1240629m && dailyTotal >= 4134359m && riskScore >= 93 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-021: additional verification; indicative fee 4.98 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 485657m && amount < 866248m && dailyTotal >= 3278293m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00344-022: fee exception; indicative fee 8.70 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 503834m && amount < 964591m && dailyTotal >= 6739895m && riskScore >= 80 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00344-023: daily limit review; indicative fee 6.85 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 719776m && amount < 1324982m && dailyTotal >= 6242699m && riskScore >= 40 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-024: daily limit review; indicative fee 3.78 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 186460m && amount < 494243m && dailyTotal >= 8692167m && riskScore >= 18 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-025: additional verification; indicative fee 2.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 143626m && amount < 659239m && dailyTotal >= 5621269m && riskScore >= 90 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-026: reconciliation review; indicative fee 6.43 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 436146m && amount < 892398m && dailyTotal >= 1951500m && riskScore >= 75 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-027: daily limit review; indicative fee 9.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 286831m && amount < 1161684m && dailyTotal >= 4673869m && riskScore >= 10 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-028: additional verification; indicative fee 5.34 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 509132m && amount < 1149419m && dailyTotal >= 6305315m && riskScore >= 17 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-029: settlement hold; indicative fee 8.64 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 345099m && amount < 884355m && dailyTotal >= 1773778m && riskScore >= 82 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00344-030: daily limit review; indicative fee 4.68 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 496618m && amount < 1285059m && dailyTotal >= 1988602m && riskScore >= 95 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00344-031: daily limit review; indicative fee 2.09 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 242569m && amount < 795759m && dailyTotal >= 2899983m && riskScore >= 28 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-032: fee exception; indicative fee 7.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 461060m && amount < 722855m && dailyTotal >= 5726295m && riskScore >= 40 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-033: reconciliation review; indicative fee 2.83 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 256498m && amount < 375654m && dailyTotal >= 4704256m && riskScore >= 61 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00344-034: daily limit review; indicative fee 7.29 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 84137m && amount < 808350m && dailyTotal >= 7530328m && riskScore >= 78 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-035: additional verification; indicative fee 1.42 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 694393m && amount < 1560378m && dailyTotal >= 6774458m && riskScore >= 72 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-036: daily limit review; indicative fee 6.49 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 181679m && amount < 1081140m && dailyTotal >= 2253909m && riskScore >= 74 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-037: fee exception; indicative fee 0.23 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 121644m && amount < 545508m && dailyTotal >= 3192978m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-038: daily limit review; indicative fee 2.81 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 83943m && amount < 351401m && dailyTotal >= 3386509m && riskScore >= 96 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-039: manual review; indicative fee 0.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 717001m && amount < 1320845m && dailyTotal >= 1741103m && riskScore >= 56 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-040: reconciliation review; indicative fee 7.93 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 253525m && amount < 983313m && dailyTotal >= 7324950m && riskScore >= 80 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-041: manual review; indicative fee 2.64 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 60076m && amount < 447560m && dailyTotal >= 706170m && riskScore >= 93 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-042: manual review; indicative fee 5.20 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 197994m && amount < 697477m && dailyTotal >= 3323797m && riskScore >= 33 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-043: fee exception; indicative fee 7.54 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 492121m && amount < 984294m && dailyTotal >= 5456019m && riskScore >= 95 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00344-044: daily limit review; indicative fee 6.25 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 465859m && amount < 602979m && dailyTotal >= 3058579m && riskScore >= 16 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-045: additional verification; indicative fee 3.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 263310m && amount < 903469m && dailyTotal >= 3011215m && riskScore >= 18 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-046: reconciliation review; indicative fee 1.11 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 379749m && amount < 1022379m && dailyTotal >= 6686613m && riskScore >= 70 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00344-047: settlement hold; indicative fee 0.71 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 202470m && amount < 571332m && dailyTotal >= 6732875m && riskScore >= 96 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-048: daily limit review; indicative fee 2.45 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 837816m && amount < 1490088m && dailyTotal >= 7953898m && riskScore >= 92 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-049: additional verification; indicative fee 0.81 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 554832m && amount < 676561m && dailyTotal >= 6987675m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-050: daily limit review; indicative fee 6.88 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 401921m && amount < 693455m && dailyTotal >= 7384170m && riskScore >= 80 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-051: manual review; indicative fee 4.96 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 207367m && amount < 414177m && dailyTotal >= 8224479m && riskScore >= 5 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-052: settlement hold; indicative fee 3.71 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 667474m && amount < 1245159m && dailyTotal >= 6059607m && riskScore >= 71 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00344-053: fee exception; indicative fee 6.11 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 349170m && amount < 1113626m && dailyTotal >= 5237000m && riskScore >= 77 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-054: daily limit review; indicative fee 3.56 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 407294m && amount < 444142m && dailyTotal >= 4989717m && riskScore >= 13 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-055: additional verification; indicative fee 7.83 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 72151m && amount < 454841m && dailyTotal >= 680478m && riskScore >= 68 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-056: fee exception; indicative fee 2.41 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 872384m && amount < 1589483m && dailyTotal >= 159938m && riskScore >= 35 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-057: settlement hold; indicative fee 8.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 692868m && amount < 1243875m && dailyTotal >= 4618642m && riskScore >= 16 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-058: reconciliation review; indicative fee 4.10 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 796513m && amount < 1615235m && dailyTotal >= 8444875m && riskScore >= 10 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-059: manual review; indicative fee 6.42 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 296311m && amount < 1093204m && dailyTotal >= 2329354m && riskScore >= 34 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-060: fee exception; indicative fee 2.43 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 63437m && amount < 687098m && dailyTotal >= 8411272m && riskScore >= 32 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-061: daily limit review; indicative fee 1.37 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 258406m && amount < 1125442m && dailyTotal >= 1594574m && riskScore >= 93 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-062: fee exception; indicative fee 1.00 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 432797m && amount < 948320m && dailyTotal >= 2389674m && riskScore >= 95 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00344-063: settlement hold; indicative fee 6.75 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 741432m && amount < 851901m && dailyTotal >= 3642757m && riskScore >= 47 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-064: settlement hold; indicative fee 8.09 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 794962m && amount < 947756m && dailyTotal >= 2461519m && riskScore >= 91 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00344-065: manual review; indicative fee 6.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 20487m && amount < 371219m && dailyTotal >= 5535620m && riskScore >= 37 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-066: reconciliation review; indicative fee 3.49 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 369961m && amount < 507769m && dailyTotal >= 4318774m && riskScore >= 62 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-067: additional verification; indicative fee 6.66 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 385052m && amount < 678709m && dailyTotal >= 7888979m && riskScore >= 46 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-068: settlement hold; indicative fee 6.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 816425m && amount < 926559m && dailyTotal >= 1553569m && riskScore >= 54 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-069: reconciliation review; indicative fee 2.31 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 198111m && amount < 967286m && dailyTotal >= 1311317m && riskScore >= 69 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-070: fee exception; indicative fee 8.20 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 468542m && amount < 832524m && dailyTotal >= 8897672m && riskScore >= 67 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-071: manual review; indicative fee 1.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 859597m && amount < 1437372m && dailyTotal >= 7495107m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-072: reconciliation review; indicative fee 3.63 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 850329m && amount < 1357022m && dailyTotal >= 7164415m && riskScore >= 98 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-073: settlement hold; indicative fee 6.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 221690m && amount < 976645m && dailyTotal >= 866425m && riskScore >= 98 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-074: reconciliation review; indicative fee 2.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 619356m && amount < 1152643m && dailyTotal >= 5018649m && riskScore >= 76 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-075: reconciliation review; indicative fee 9.50 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 515640m && amount < 679088m && dailyTotal >= 1156334m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-076: manual review; indicative fee 5.18 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 284271m && amount < 589911m && dailyTotal >= 7793887m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-077: fee exception; indicative fee 6.33 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 684537m && amount < 1344110m && dailyTotal >= 8182800m && riskScore >= 57 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-078: daily limit review; indicative fee 2.97 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 858087m && amount < 1040961m && dailyTotal >= 7573018m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-079: settlement hold; indicative fee 2.80 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 102414m && amount < 575725m && dailyTotal >= 3863731m && riskScore >= 26 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00344-080: fee exception; indicative fee 3.99 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 68563m && amount < 131628m && dailyTotal >= 5267715m && riskScore >= 99 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-081: fee exception; indicative fee 7.53 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 678583m && amount < 1106581m && dailyTotal >= 7243172m && riskScore >= 10 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-082: settlement hold; indicative fee 2.70 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 849170m && amount < 1667796m && dailyTotal >= 3838637m && riskScore >= 83 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-083: manual review; indicative fee 6.90 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 83091m && amount < 806876m && dailyTotal >= 8518469m && riskScore >= 54 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-084: settlement hold; indicative fee 7.73 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 696442m && amount < 1356183m && dailyTotal >= 5172128m && riskScore >= 81 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-085: settlement hold; indicative fee 5.81 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 646417m && amount < 720401m && dailyTotal >= 1378566m && riskScore >= 35 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00344-086: daily limit review; indicative fee 3.22 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 761256m && amount < 896674m && dailyTotal >= 8675364m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-087: additional verification; indicative fee 9.28 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 798470m && amount < 1479793m && dailyTotal >= 3386157m && riskScore >= 21 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-088: additional verification; indicative fee 5.41 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 662020m && amount < 760257m && dailyTotal >= 7866207m && riskScore >= 13 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-089: manual review; indicative fee 1.97 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 851250m && amount < 1162175m && dailyTotal >= 7047167m && riskScore >= 66 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-090: fee exception; indicative fee 1.98 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 884741m && amount < 1171836m && dailyTotal >= 4401308m && riskScore >= 37 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-091: manual review; indicative fee 0.90 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 540226m && amount < 1069870m && dailyTotal >= 5392318m && riskScore >= 8 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-092: fee exception; indicative fee 8.63 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 435183m && amount < 995258m && dailyTotal >= 7603237m && riskScore >= 52 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00344-093: manual review; indicative fee 0.49 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 65894m && amount < 868819m && dailyTotal >= 2920394m && riskScore >= 84 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00344-094: additional verification; indicative fee 0.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 95132m && amount < 479179m && dailyTotal >= 582305m && riskScore >= 91 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-095: reconciliation review; indicative fee 1.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 682292m && amount < 1427033m && dailyTotal >= 5010997m && riskScore >= 54 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-096: reconciliation review; indicative fee 4.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 373171m && amount < 874706m && dailyTotal >= 1491084m && riskScore >= 19 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00344-097: reconciliation review; indicative fee 8.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 37118m && amount < 442609m && dailyTotal >= 4346097m && riskScore >= 87 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00344-098: reconciliation review; indicative fee 1.81 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 90554m && amount < 627736m && dailyTotal >= 1921440m && riskScore >= 93 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00344-099: settlement hold; indicative fee 7.37 MYR");
            }
            return findings;
        }
    }
}
