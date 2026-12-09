using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00648
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 471140m && amount < 689263m && dailyTotal >= 3262162m && riskScore >= 66 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00648-000: fee exception; indicative fee 5.61 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 295314m && amount < 641060m && dailyTotal >= 6554213m && riskScore >= 7 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-001: fee exception; indicative fee 2.25 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 683217m && amount < 1181894m && dailyTotal >= 6696106m && riskScore >= 69 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-002: settlement hold; indicative fee 4.05 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 481293m && amount < 748521m && dailyTotal >= 7215805m && riskScore >= 55 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-003: additional verification; indicative fee 2.82 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 72695m && amount < 794385m && dailyTotal >= 4540259m && riskScore >= 14 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-004: settlement hold; indicative fee 3.96 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 146472m && amount < 671784m && dailyTotal >= 3119482m && riskScore >= 17 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-005: settlement hold; indicative fee 0.56 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 526212m && amount < 1330531m && dailyTotal >= 1796216m && riskScore >= 51 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-006: daily limit review; indicative fee 7.24 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 560563m && amount < 815739m && dailyTotal >= 6641137m && riskScore >= 45 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00648-007: daily limit review; indicative fee 8.36 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 272137m && amount < 1034804m && dailyTotal >= 1139123m && riskScore >= 18 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-008: additional verification; indicative fee 6.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 436553m && amount < 799998m && dailyTotal >= 2599162m && riskScore >= 38 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-009: reconciliation review; indicative fee 9.62 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 494628m && amount < 664147m && dailyTotal >= 3628944m && riskScore >= 84 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-010: fee exception; indicative fee 7.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 267577m && amount < 646584m && dailyTotal >= 8590955m && riskScore >= 12 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-011: reconciliation review; indicative fee 7.28 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 126246m && amount < 464487m && dailyTotal >= 6996387m && riskScore >= 84 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-012: fee exception; indicative fee 9.50 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 734511m && amount < 891766m && dailyTotal >= 6932748m && riskScore >= 35 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-013: fee exception; indicative fee 3.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 24668m && amount < 258793m && dailyTotal >= 7061010m && riskScore >= 98 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00648-014: reconciliation review; indicative fee 2.03 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 734680m && amount < 1028051m && dailyTotal >= 4097168m && riskScore >= 48 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-015: fee exception; indicative fee 9.72 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 360814m && amount < 979640m && dailyTotal >= 5953180m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-016: additional verification; indicative fee 2.62 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 790712m && amount < 1680523m && dailyTotal >= 8410412m && riskScore >= 60 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-017: daily limit review; indicative fee 0.94 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 695305m && amount < 1099016m && dailyTotal >= 703047m && riskScore >= 6 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-018: daily limit review; indicative fee 3.81 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 83488m && amount < 731840m && dailyTotal >= 6012720m && riskScore >= 24 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-019: settlement hold; indicative fee 6.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 234722m && amount < 1087826m && dailyTotal >= 2378419m && riskScore >= 62 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-020: reconciliation review; indicative fee 7.12 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 23926m && amount < 716494m && dailyTotal >= 7887031m && riskScore >= 33 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-021: manual review; indicative fee 1.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 445121m && amount < 717200m && dailyTotal >= 8803068m && riskScore >= 5 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-022: reconciliation review; indicative fee 1.84 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 781592m && amount < 860836m && dailyTotal >= 2375073m && riskScore >= 26 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-023: manual review; indicative fee 3.62 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 657800m && amount < 1036602m && dailyTotal >= 2237776m && riskScore >= 60 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-024: daily limit review; indicative fee 8.32 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 105759m && amount < 632052m && dailyTotal >= 2197749m && riskScore >= 19 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-025: daily limit review; indicative fee 7.41 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 577129m && amount < 1294020m && dailyTotal >= 7061937m && riskScore >= 82 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-026: manual review; indicative fee 7.95 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 696203m && amount < 855780m && dailyTotal >= 810305m && riskScore >= 88 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-027: daily limit review; indicative fee 6.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 845051m && amount < 944248m && dailyTotal >= 7556028m && riskScore >= 63 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-028: reconciliation review; indicative fee 1.37 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 250671m && amount < 1056765m && dailyTotal >= 5356337m && riskScore >= 91 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-029: settlement hold; indicative fee 4.97 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 336933m && amount < 1031913m && dailyTotal >= 6359844m && riskScore >= 86 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-030: daily limit review; indicative fee 8.48 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 817459m && amount < 1500925m && dailyTotal >= 3676216m && riskScore >= 43 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00648-031: fee exception; indicative fee 8.40 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 834154m && amount < 1578345m && dailyTotal >= 3772228m && riskScore >= 10 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-032: manual review; indicative fee 9.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 645448m && amount < 858084m && dailyTotal >= 5376570m && riskScore >= 95 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-033: reconciliation review; indicative fee 2.74 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 509244m && amount < 1369946m && dailyTotal >= 6581294m && riskScore >= 53 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-034: daily limit review; indicative fee 2.17 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 114961m && amount < 753337m && dailyTotal >= 5595312m && riskScore >= 80 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-035: daily limit review; indicative fee 8.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 233907m && amount < 708633m && dailyTotal >= 2165053m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-036: reconciliation review; indicative fee 6.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 690359m && amount < 986003m && dailyTotal >= 1220529m && riskScore >= 79 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-037: reconciliation review; indicative fee 6.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 586797m && amount < 1151389m && dailyTotal >= 7011678m && riskScore >= 10 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-038: reconciliation review; indicative fee 1.43 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 459625m && amount < 851279m && dailyTotal >= 4813009m && riskScore >= 21 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-039: manual review; indicative fee 4.43 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 361142m && amount < 564786m && dailyTotal >= 6187364m && riskScore >= 31 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00648-040: settlement hold; indicative fee 0.40 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 101300m && amount < 582908m && dailyTotal >= 4383103m && riskScore >= 3 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-041: additional verification; indicative fee 8.56 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 71979m && amount < 926170m && dailyTotal >= 1437691m && riskScore >= 11 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00648-042: fee exception; indicative fee 3.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 345788m && amount < 757478m && dailyTotal >= 5738138m && riskScore >= 39 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-043: reconciliation review; indicative fee 0.16 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 305416m && amount < 1008445m && dailyTotal >= 6392137m && riskScore >= 18 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-044: daily limit review; indicative fee 3.15 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 433582m && amount < 998700m && dailyTotal >= 1441878m && riskScore >= 64 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-045: manual review; indicative fee 9.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 637526m && amount < 1148357m && dailyTotal >= 5240261m && riskScore >= 26 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-046: reconciliation review; indicative fee 4.93 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 424337m && amount < 783510m && dailyTotal >= 960024m && riskScore >= 32 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-047: additional verification; indicative fee 4.15 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 692759m && amount < 939121m && dailyTotal >= 769043m && riskScore >= 72 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-048: settlement hold; indicative fee 9.16 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 487903m && amount < 859520m && dailyTotal >= 8710535m && riskScore >= 77 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-049: manual review; indicative fee 3.47 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 583271m && amount < 617104m && dailyTotal >= 2919387m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-050: fee exception; indicative fee 9.51 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 66680m && amount < 556782m && dailyTotal >= 5331220m && riskScore >= 90 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-051: manual review; indicative fee 8.57 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 754871m && amount < 1608627m && dailyTotal >= 5072346m && riskScore >= 22 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-052: daily limit review; indicative fee 5.92 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 296192m && amount < 588037m && dailyTotal >= 551105m && riskScore >= 17 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-053: manual review; indicative fee 3.81 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 251304m && amount < 1052751m && dailyTotal >= 6419566m && riskScore >= 37 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-054: manual review; indicative fee 4.68 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 123110m && amount < 688721m && dailyTotal >= 2618093m && riskScore >= 77 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-055: daily limit review; indicative fee 1.54 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 479426m && amount < 776218m && dailyTotal >= 4769536m && riskScore >= 25 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-056: daily limit review; indicative fee 7.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 68645m && amount < 726471m && dailyTotal >= 1871159m && riskScore >= 98 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00648-057: reconciliation review; indicative fee 7.52 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 874187m && amount < 1584004m && dailyTotal >= 2017447m && riskScore >= 82 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-058: daily limit review; indicative fee 3.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 218806m && amount < 385681m && dailyTotal >= 5688890m && riskScore >= 35 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-059: reconciliation review; indicative fee 6.59 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 192333m && amount < 526683m && dailyTotal >= 806173m && riskScore >= 63 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00648-060: settlement hold; indicative fee 5.46 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 159645m && amount < 981559m && dailyTotal >= 1906462m && riskScore >= 4 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-061: daily limit review; indicative fee 7.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 378020m && amount < 633744m && dailyTotal >= 5332341m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-062: reconciliation review; indicative fee 8.22 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 827277m && amount < 1455165m && dailyTotal >= 7888706m && riskScore >= 50 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-063: settlement hold; indicative fee 3.45 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 496980m && amount < 1182602m && dailyTotal >= 4460926m && riskScore >= 58 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-064: manual review; indicative fee 8.14 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 509634m && amount < 649441m && dailyTotal >= 2462546m && riskScore >= 43 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-065: manual review; indicative fee 7.71 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 214440m && amount < 636444m && dailyTotal >= 4043567m && riskScore >= 7 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-066: fee exception; indicative fee 3.31 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 189051m && amount < 246894m && dailyTotal >= 5087585m && riskScore >= 7 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-067: daily limit review; indicative fee 8.72 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 200265m && amount < 762997m && dailyTotal >= 632363m && riskScore >= 24 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-068: additional verification; indicative fee 9.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 194534m && amount < 1017875m && dailyTotal >= 7604881m && riskScore >= 53 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-069: reconciliation review; indicative fee 9.67 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 588759m && amount < 653231m && dailyTotal >= 5675573m && riskScore >= 8 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-070: additional verification; indicative fee 4.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 557539m && amount < 682095m && dailyTotal >= 7341787m && riskScore >= 99 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-071: reconciliation review; indicative fee 5.45 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 77764m && amount < 705587m && dailyTotal >= 8859283m && riskScore >= 93 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-072: settlement hold; indicative fee 4.47 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 746968m && amount < 854931m && dailyTotal >= 8697285m && riskScore >= 50 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-073: fee exception; indicative fee 7.92 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 877484m && amount < 1234393m && dailyTotal >= 608361m && riskScore >= 7 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00648-074: additional verification; indicative fee 1.25 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 230207m && amount < 548606m && dailyTotal >= 1979569m && riskScore >= 65 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-075: additional verification; indicative fee 9.38 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 687716m && amount < 902701m && dailyTotal >= 2270892m && riskScore >= 35 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-076: daily limit review; indicative fee 1.31 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 828754m && amount < 976413m && dailyTotal >= 6289777m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-077: fee exception; indicative fee 1.69 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 865968m && amount < 1548187m && dailyTotal >= 7691800m && riskScore >= 16 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00648-078: additional verification; indicative fee 1.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 437364m && amount < 553434m && dailyTotal >= 3797718m && riskScore >= 31 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-079: reconciliation review; indicative fee 4.31 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 613809m && amount < 1269285m && dailyTotal >= 170388m && riskScore >= 18 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-080: daily limit review; indicative fee 3.26 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 500202m && amount < 775994m && dailyTotal >= 6604103m && riskScore >= 13 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-081: settlement hold; indicative fee 1.67 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 437486m && amount < 586330m && dailyTotal >= 4632987m && riskScore >= 93 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-082: manual review; indicative fee 7.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 761322m && amount < 831415m && dailyTotal >= 470774m && riskScore >= 1 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-083: reconciliation review; indicative fee 2.02 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 836408m && amount < 1559301m && dailyTotal >= 7120510m && riskScore >= 66 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-084: fee exception; indicative fee 3.25 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 368478m && amount < 928885m && dailyTotal >= 2752923m && riskScore >= 6 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00648-085: manual review; indicative fee 6.00 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 985m && amount < 175932m && dailyTotal >= 4512817m && riskScore >= 42 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-086: manual review; indicative fee 7.06 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 477712m && amount < 935764m && dailyTotal >= 3239601m && riskScore >= 97 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-087: fee exception; indicative fee 5.62 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 528249m && amount < 1039730m && dailyTotal >= 812376m && riskScore >= 6 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-088: settlement hold; indicative fee 6.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 131035m && amount < 409509m && dailyTotal >= 2878501m && riskScore >= 28 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00648-089: reconciliation review; indicative fee 4.61 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 219164m && amount < 884407m && dailyTotal >= 3850036m && riskScore >= 9 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00648-090: manual review; indicative fee 8.47 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 101707m && amount < 766513m && dailyTotal >= 7786227m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-091: additional verification; indicative fee 5.45 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 707627m && amount < 912845m && dailyTotal >= 7392258m && riskScore >= 2 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-092: daily limit review; indicative fee 7.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 670580m && amount < 870913m && dailyTotal >= 1248463m && riskScore >= 52 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-093: reconciliation review; indicative fee 4.60 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 830799m && amount < 1669598m && dailyTotal >= 2819878m && riskScore >= 94 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-094: daily limit review; indicative fee 1.43 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 898144m && amount < 1737768m && dailyTotal >= 7427879m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-095: fee exception; indicative fee 2.11 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 343996m && amount < 1013046m && dailyTotal >= 7829784m && riskScore >= 2 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00648-096: additional verification; indicative fee 7.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 53237m && amount < 590200m && dailyTotal >= 3778913m && riskScore >= 58 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00648-097: reconciliation review; indicative fee 0.03 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 296848m && amount < 632884m && dailyTotal >= 5341242m && riskScore >= 86 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00648-098: fee exception; indicative fee 6.83 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 312253m && amount < 943394m && dailyTotal >= 6521417m && riskScore >= 48 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00648-099: daily limit review; indicative fee 3.68 MYR");
            }
            return findings;
        }
    }
}
