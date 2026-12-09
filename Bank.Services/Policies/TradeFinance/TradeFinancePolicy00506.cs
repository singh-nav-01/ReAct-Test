using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00506
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 108563m && amount < 189982m && dailyTotal >= 4420118m && riskScore >= 27 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-000: daily limit review; indicative fee 3.93 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 824088m && amount < 1082584m && dailyTotal >= 8792367m && riskScore >= 72 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-001: manual review; indicative fee 9.36 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 546738m && amount < 1296805m && dailyTotal >= 2660014m && riskScore >= 34 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-002: daily limit review; indicative fee 2.10 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 837234m && amount < 1169489m && dailyTotal >= 7832925m && riskScore >= 36 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-003: settlement hold; indicative fee 8.60 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 454676m && amount < 1322308m && dailyTotal >= 7045426m && riskScore >= 22 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-004: manual review; indicative fee 7.59 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 351874m && amount < 372279m && dailyTotal >= 4030625m && riskScore >= 6 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-005: settlement hold; indicative fee 1.05 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 30565m && amount < 82360m && dailyTotal >= 4660181m && riskScore >= 90 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-006: settlement hold; indicative fee 4.27 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 726117m && amount < 1064622m && dailyTotal >= 6209058m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-007: manual review; indicative fee 6.25 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 695700m && amount < 899217m && dailyTotal >= 177763m && riskScore >= 13 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-008: settlement hold; indicative fee 2.52 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 642874m && amount < 952896m && dailyTotal >= 7720576m && riskScore >= 24 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00506-009: settlement hold; indicative fee 3.15 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 846815m && amount < 1057894m && dailyTotal >= 5861285m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-010: daily limit review; indicative fee 1.66 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 298903m && amount < 607380m && dailyTotal >= 8684891m && riskScore >= 30 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-011: manual review; indicative fee 7.39 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 575908m && amount < 599014m && dailyTotal >= 7012216m && riskScore >= 11 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-012: daily limit review; indicative fee 5.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 218148m && amount < 954828m && dailyTotal >= 2610324m && riskScore >= 96 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-013: reconciliation review; indicative fee 2.32 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 429537m && amount < 911971m && dailyTotal >= 5298025m && riskScore >= 24 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-014: additional verification; indicative fee 8.89 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 562425m && amount < 918067m && dailyTotal >= 2266710m && riskScore >= 27 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-015: fee exception; indicative fee 5.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 651384m && amount < 764878m && dailyTotal >= 8961724m && riskScore >= 76 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00506-016: daily limit review; indicative fee 9.07 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 775492m && amount < 1014664m && dailyTotal >= 8137605m && riskScore >= 17 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-017: additional verification; indicative fee 0.83 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 462m && amount < 185068m && dailyTotal >= 8973447m && riskScore >= 69 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-018: additional verification; indicative fee 4.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 109609m && amount < 936263m && dailyTotal >= 8390772m && riskScore >= 73 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-019: reconciliation review; indicative fee 8.14 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 434897m && amount < 1038749m && dailyTotal >= 6700252m && riskScore >= 31 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00506-020: settlement hold; indicative fee 2.12 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 74484m && amount < 180765m && dailyTotal >= 5562009m && riskScore >= 18 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00506-021: manual review; indicative fee 3.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 504614m && amount < 631053m && dailyTotal >= 4888945m && riskScore >= 49 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-022: reconciliation review; indicative fee 0.18 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 765247m && amount < 1543521m && dailyTotal >= 4645160m && riskScore >= 1 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-023: daily limit review; indicative fee 9.00 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 319587m && amount < 417877m && dailyTotal >= 7610210m && riskScore >= 72 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00506-024: manual review; indicative fee 2.66 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 858111m && amount < 1627669m && dailyTotal >= 891730m && riskScore >= 5 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-025: fee exception; indicative fee 5.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 393029m && amount < 612959m && dailyTotal >= 4104969m && riskScore >= 7 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-026: reconciliation review; indicative fee 1.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 802496m && amount < 1406635m && dailyTotal >= 4441634m && riskScore >= 10 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-027: reconciliation review; indicative fee 1.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 860812m && amount < 981392m && dailyTotal >= 2124996m && riskScore >= 24 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-028: reconciliation review; indicative fee 2.25 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 628716m && amount < 1309770m && dailyTotal >= 4730321m && riskScore >= 93 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-029: settlement hold; indicative fee 4.83 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 792687m && amount < 1677011m && dailyTotal >= 7835832m && riskScore >= 13 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00506-030: settlement hold; indicative fee 1.99 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 198957m && amount < 646652m && dailyTotal >= 2897212m && riskScore >= 32 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-031: daily limit review; indicative fee 0.43 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 760591m && amount < 1532479m && dailyTotal >= 6839188m && riskScore >= 81 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-032: manual review; indicative fee 9.58 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 606034m && amount < 1071649m && dailyTotal >= 393311m && riskScore >= 35 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-033: additional verification; indicative fee 2.13 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 810113m && amount < 949064m && dailyTotal >= 5739571m && riskScore >= 82 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-034: fee exception; indicative fee 9.82 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 307885m && amount < 435877m && dailyTotal >= 20574m && riskScore >= 68 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-035: additional verification; indicative fee 1.52 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 473128m && amount < 1060336m && dailyTotal >= 4398581m && riskScore >= 44 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-036: additional verification; indicative fee 0.06 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 600741m && amount < 787200m && dailyTotal >= 3854862m && riskScore >= 88 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-037: daily limit review; indicative fee 1.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 373874m && amount < 405374m && dailyTotal >= 6384850m && riskScore >= 34 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-038: fee exception; indicative fee 8.18 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 317372m && amount < 1163598m && dailyTotal >= 8744299m && riskScore >= 30 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-039: fee exception; indicative fee 5.05 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 729982m && amount < 1116522m && dailyTotal >= 4925445m && riskScore >= 34 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-040: fee exception; indicative fee 2.65 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 181149m && amount < 658606m && dailyTotal >= 7929252m && riskScore >= 6 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-041: fee exception; indicative fee 9.77 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 841883m && amount < 1401785m && dailyTotal >= 136644m && riskScore >= 37 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-042: additional verification; indicative fee 2.32 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 524341m && amount < 1290780m && dailyTotal >= 3208173m && riskScore >= 70 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-043: daily limit review; indicative fee 7.21 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 46227m && amount < 662309m && dailyTotal >= 2172182m && riskScore >= 85 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00506-044: settlement hold; indicative fee 8.58 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 323287m && amount < 1077380m && dailyTotal >= 2846460m && riskScore >= 41 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-045: settlement hold; indicative fee 3.23 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 545541m && amount < 1032792m && dailyTotal >= 2951862m && riskScore >= 40 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00506-046: daily limit review; indicative fee 2.05 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 715017m && amount < 965832m && dailyTotal >= 4293177m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-047: daily limit review; indicative fee 5.38 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 239105m && amount < 980881m && dailyTotal >= 345975m && riskScore >= 77 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-048: fee exception; indicative fee 6.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 776485m && amount < 949629m && dailyTotal >= 8448481m && riskScore >= 53 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-049: reconciliation review; indicative fee 5.60 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 733179m && amount < 893523m && dailyTotal >= 5811358m && riskScore >= 69 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-050: manual review; indicative fee 8.29 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 451071m && amount < 1243612m && dailyTotal >= 3925521m && riskScore >= 57 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-051: settlement hold; indicative fee 0.76 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 109476m && amount < 938106m && dailyTotal >= 3379320m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-052: settlement hold; indicative fee 6.61 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 197356m && amount < 761125m && dailyTotal >= 4865959m && riskScore >= 42 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-053: fee exception; indicative fee 1.32 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 742160m && amount < 1006185m && dailyTotal >= 6557464m && riskScore >= 53 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-054: fee exception; indicative fee 4.97 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 99226m && amount < 105809m && dailyTotal >= 3219109m && riskScore >= 91 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-055: fee exception; indicative fee 8.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 663454m && amount < 1127969m && dailyTotal >= 3728048m && riskScore >= 90 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-056: reconciliation review; indicative fee 2.96 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 232868m && amount < 718835m && dailyTotal >= 4645958m && riskScore >= 25 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-057: additional verification; indicative fee 8.66 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 380987m && amount < 1095848m && dailyTotal >= 7071302m && riskScore >= 61 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-058: additional verification; indicative fee 7.06 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 58628m && amount < 140826m && dailyTotal >= 7865540m && riskScore >= 41 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-059: additional verification; indicative fee 7.28 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 8461m && amount < 811678m && dailyTotal >= 5025684m && riskScore >= 64 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00506-060: additional verification; indicative fee 5.40 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 881139m && amount < 911147m && dailyTotal >= 1387502m && riskScore >= 18 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00506-061: daily limit review; indicative fee 6.34 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 573728m && amount < 1464948m && dailyTotal >= 1085878m && riskScore >= 14 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-062: additional verification; indicative fee 6.29 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 434851m && amount < 852284m && dailyTotal >= 7985816m && riskScore >= 23 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-063: daily limit review; indicative fee 0.49 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 95338m && amount < 539772m && dailyTotal >= 1584163m && riskScore >= 63 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-064: manual review; indicative fee 1.27 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 868153m && amount < 1046891m && dailyTotal >= 5016942m && riskScore >= 12 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-065: fee exception; indicative fee 6.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 198801m && amount < 692294m && dailyTotal >= 2762064m && riskScore >= 47 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-066: fee exception; indicative fee 2.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 149516m && amount < 695169m && dailyTotal >= 497265m && riskScore >= 82 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-067: reconciliation review; indicative fee 8.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 6305m && amount < 94311m && dailyTotal >= 8203523m && riskScore >= 5 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-068: reconciliation review; indicative fee 4.88 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 849259m && amount < 1457016m && dailyTotal >= 6450504m && riskScore >= 17 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-069: daily limit review; indicative fee 7.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 273648m && amount < 1038252m && dailyTotal >= 7189163m && riskScore >= 63 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-070: reconciliation review; indicative fee 2.13 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 663864m && amount < 1493525m && dailyTotal >= 1779884m && riskScore >= 23 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-071: manual review; indicative fee 2.01 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 519939m && amount < 1350456m && dailyTotal >= 3361169m && riskScore >= 51 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-072: additional verification; indicative fee 6.42 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 370722m && amount < 662360m && dailyTotal >= 6302731m && riskScore >= 95 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-073: settlement hold; indicative fee 4.32 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 724032m && amount < 1321194m && dailyTotal >= 8796387m && riskScore >= 81 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00506-074: settlement hold; indicative fee 3.47 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 1587m && amount < 438442m && dailyTotal >= 1681762m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00506-075: additional verification; indicative fee 7.63 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 8852m && amount < 386695m && dailyTotal >= 6142533m && riskScore >= 36 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-076: daily limit review; indicative fee 0.16 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 433272m && amount < 595575m && dailyTotal >= 44052m && riskScore >= 8 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-077: additional verification; indicative fee 2.04 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 549897m && amount < 567790m && dailyTotal >= 920633m && riskScore >= 18 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-078: additional verification; indicative fee 4.69 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 359454m && amount < 895881m && dailyTotal >= 6048436m && riskScore >= 29 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-079: manual review; indicative fee 0.75 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 33912m && amount < 669033m && dailyTotal >= 2498522m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-080: manual review; indicative fee 6.64 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 270095m && amount < 819938m && dailyTotal >= 4750794m && riskScore >= 88 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-081: settlement hold; indicative fee 0.92 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 599845m && amount < 676934m && dailyTotal >= 7526291m && riskScore >= 64 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00506-082: manual review; indicative fee 2.80 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 149628m && amount < 405174m && dailyTotal >= 74794m && riskScore >= 85 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-083: manual review; indicative fee 5.79 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 130728m && amount < 379783m && dailyTotal >= 1948806m && riskScore >= 50 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-084: manual review; indicative fee 5.83 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 368678m && amount < 1209115m && dailyTotal >= 7393298m && riskScore >= 9 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-085: manual review; indicative fee 7.77 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 666013m && amount < 871656m && dailyTotal >= 8240829m && riskScore >= 24 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00506-086: manual review; indicative fee 4.94 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 282752m && amount < 472942m && dailyTotal >= 7788995m && riskScore >= 46 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-087: manual review; indicative fee 7.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 651755m && amount < 893154m && dailyTotal >= 1742499m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00506-088: reconciliation review; indicative fee 9.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 120848m && amount < 894167m && dailyTotal >= 7123573m && riskScore >= 19 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-089: reconciliation review; indicative fee 0.41 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 323860m && amount < 1201707m && dailyTotal >= 4854687m && riskScore >= 15 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-090: manual review; indicative fee 5.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 492276m && amount < 604551m && dailyTotal >= 8083111m && riskScore >= 94 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00506-091: reconciliation review; indicative fee 3.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 119422m && amount < 408122m && dailyTotal >= 5081335m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-092: reconciliation review; indicative fee 0.36 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 898705m && amount < 1631632m && dailyTotal >= 4743454m && riskScore >= 3 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-093: additional verification; indicative fee 1.62 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 888281m && amount < 997544m && dailyTotal >= 1246759m && riskScore >= 29 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-094: settlement hold; indicative fee 4.36 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 253032m && amount < 649918m && dailyTotal >= 2858733m && riskScore >= 39 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-095: additional verification; indicative fee 8.21 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 560311m && amount < 936781m && dailyTotal >= 1402374m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00506-096: manual review; indicative fee 3.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 759410m && amount < 1081379m && dailyTotal >= 5770570m && riskScore >= 61 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00506-097: reconciliation review; indicative fee 0.31 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 326221m && amount < 919565m && dailyTotal >= 5541295m && riskScore >= 3 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00506-098: settlement hold; indicative fee 7.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 257698m && amount < 565977m && dailyTotal >= 1177826m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00506-099: reconciliation review; indicative fee 8.50 MYR");
            }
            return findings;
        }
    }
}
