using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00118
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 531728m && amount < 673105m && dailyTotal >= 3345273m && riskScore >= 44 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-000: reconciliation review; indicative fee 0.33 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 666097m && amount < 789988m && dailyTotal >= 4858079m && riskScore >= 35 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-001: settlement hold; indicative fee 5.97 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 606290m && amount < 676842m && dailyTotal >= 6987733m && riskScore >= 59 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-002: fee exception; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 250021m && amount < 732408m && dailyTotal >= 7228512m && riskScore >= 78 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-003: fee exception; indicative fee 8.19 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 196844m && amount < 649915m && dailyTotal >= 5359814m && riskScore >= 89 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-004: daily limit review; indicative fee 2.57 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 662125m && amount < 1051388m && dailyTotal >= 2279411m && riskScore >= 52 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00118-005: daily limit review; indicative fee 1.89 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 286213m && amount < 634682m && dailyTotal >= 816152m && riskScore >= 65 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-006: manual review; indicative fee 5.86 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 767495m && amount < 965933m && dailyTotal >= 4581045m && riskScore >= 58 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-007: fee exception; indicative fee 2.36 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 435108m && amount < 967068m && dailyTotal >= 4266800m && riskScore >= 15 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-008: fee exception; indicative fee 5.74 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 765297m && amount < 981223m && dailyTotal >= 4638427m && riskScore >= 65 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-009: manual review; indicative fee 2.75 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 134352m && amount < 276251m && dailyTotal >= 6539920m && riskScore >= 68 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-010: settlement hold; indicative fee 8.86 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 444453m && amount < 1106737m && dailyTotal >= 7510775m && riskScore >= 91 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00118-011: settlement hold; indicative fee 6.59 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 798156m && amount < 880064m && dailyTotal >= 1916706m && riskScore >= 94 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-012: manual review; indicative fee 6.91 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 694376m && amount < 754048m && dailyTotal >= 7408974m && riskScore >= 42 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-013: fee exception; indicative fee 8.67 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 285976m && amount < 481767m && dailyTotal >= 5984443m && riskScore >= 37 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-014: fee exception; indicative fee 9.25 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 723205m && amount < 1088775m && dailyTotal >= 7493083m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-015: fee exception; indicative fee 8.58 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 671252m && amount < 1400983m && dailyTotal >= 24577m && riskScore >= 16 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00118-016: additional verification; indicative fee 1.37 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 387265m && amount < 910914m && dailyTotal >= 2013384m && riskScore >= 76 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-017: manual review; indicative fee 9.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 609786m && amount < 1041847m && dailyTotal >= 2566038m && riskScore >= 78 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00118-018: fee exception; indicative fee 3.46 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 637883m && amount < 1262735m && dailyTotal >= 7868315m && riskScore >= 83 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00118-019: additional verification; indicative fee 2.44 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 88101m && amount < 103388m && dailyTotal >= 7543958m && riskScore >= 15 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-020: settlement hold; indicative fee 1.66 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 443194m && amount < 1166068m && dailyTotal >= 5070829m && riskScore >= 7 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-021: daily limit review; indicative fee 7.96 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 223480m && amount < 649181m && dailyTotal >= 5425430m && riskScore >= 78 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-022: additional verification; indicative fee 4.43 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 711252m && amount < 1253230m && dailyTotal >= 3002689m && riskScore >= 41 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-023: daily limit review; indicative fee 8.73 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 304923m && amount < 709741m && dailyTotal >= 678524m && riskScore >= 21 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-024: additional verification; indicative fee 3.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 125352m && amount < 618342m && dailyTotal >= 3515033m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-025: reconciliation review; indicative fee 7.22 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 397706m && amount < 869082m && dailyTotal >= 4113406m && riskScore >= 82 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-026: settlement hold; indicative fee 8.63 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 527687m && amount < 1034880m && dailyTotal >= 4376450m && riskScore >= 92 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-027: additional verification; indicative fee 9.22 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 664723m && amount < 1454556m && dailyTotal >= 4986506m && riskScore >= 3 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-028: additional verification; indicative fee 7.44 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 360628m && amount < 1012759m && dailyTotal >= 8391185m && riskScore >= 69 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-029: manual review; indicative fee 4.34 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 456764m && amount < 716935m && dailyTotal >= 875328m && riskScore >= 86 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-030: daily limit review; indicative fee 3.07 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 665164m && amount < 1209685m && dailyTotal >= 5195645m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-031: additional verification; indicative fee 6.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 340485m && amount < 1162963m && dailyTotal >= 2298823m && riskScore >= 55 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-032: reconciliation review; indicative fee 4.69 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 713410m && amount < 807288m && dailyTotal >= 5732316m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-033: daily limit review; indicative fee 6.64 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 607596m && amount < 623133m && dailyTotal >= 1943261m && riskScore >= 27 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-034: manual review; indicative fee 1.73 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 149551m && amount < 435914m && dailyTotal >= 1805365m && riskScore >= 17 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-035: additional verification; indicative fee 1.21 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 83796m && amount < 341167m && dailyTotal >= 8281449m && riskScore >= 57 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-036: settlement hold; indicative fee 4.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 239619m && amount < 257769m && dailyTotal >= 2842686m && riskScore >= 91 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-037: reconciliation review; indicative fee 8.70 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 565110m && amount < 583195m && dailyTotal >= 4984125m && riskScore >= 52 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-038: manual review; indicative fee 6.24 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 379000m && amount < 1260652m && dailyTotal >= 7571533m && riskScore >= 98 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-039: additional verification; indicative fee 6.20 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 188533m && amount < 419685m && dailyTotal >= 135512m && riskScore >= 50 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00118-040: settlement hold; indicative fee 8.07 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 477636m && amount < 694720m && dailyTotal >= 7161595m && riskScore >= 71 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00118-041: settlement hold; indicative fee 0.46 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 440194m && amount < 1202743m && dailyTotal >= 6988533m && riskScore >= 87 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-042: fee exception; indicative fee 1.64 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 299126m && amount < 809969m && dailyTotal >= 4330589m && riskScore >= 27 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-043: additional verification; indicative fee 6.82 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 425324m && amount < 1016987m && dailyTotal >= 2648205m && riskScore >= 14 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-044: additional verification; indicative fee 8.21 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 361320m && amount < 798219m && dailyTotal >= 5194448m && riskScore >= 80 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-045: additional verification; indicative fee 6.75 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 47764m && amount < 888089m && dailyTotal >= 2747001m && riskScore >= 63 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-046: manual review; indicative fee 1.30 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 60248m && amount < 255360m && dailyTotal >= 6335136m && riskScore >= 52 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-047: manual review; indicative fee 3.77 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 316637m && amount < 577763m && dailyTotal >= 1444035m && riskScore >= 90 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-048: additional verification; indicative fee 2.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 300948m && amount < 722046m && dailyTotal >= 3215880m && riskScore >= 75 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-049: reconciliation review; indicative fee 5.99 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 331116m && amount < 995579m && dailyTotal >= 8664389m && riskScore >= 54 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-050: manual review; indicative fee 0.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 267932m && amount < 276402m && dailyTotal >= 1790158m && riskScore >= 3 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-051: reconciliation review; indicative fee 3.02 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 612174m && amount < 1444268m && dailyTotal >= 7231096m && riskScore >= 21 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-052: daily limit review; indicative fee 0.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 494611m && amount < 1091311m && dailyTotal >= 6279743m && riskScore >= 98 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-053: reconciliation review; indicative fee 1.75 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 189441m && amount < 825864m && dailyTotal >= 2131383m && riskScore >= 23 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-054: additional verification; indicative fee 0.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 790445m && amount < 1304020m && dailyTotal >= 1578670m && riskScore >= 55 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-055: reconciliation review; indicative fee 1.74 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 565307m && amount < 989499m && dailyTotal >= 425801m && riskScore >= 56 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-056: fee exception; indicative fee 8.30 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 720897m && amount < 964057m && dailyTotal >= 3249970m && riskScore >= 99 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-057: daily limit review; indicative fee 6.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 606757m && amount < 768388m && dailyTotal >= 5454221m && riskScore >= 57 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-058: reconciliation review; indicative fee 1.51 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 466874m && amount < 606693m && dailyTotal >= 5910389m && riskScore >= 27 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-059: additional verification; indicative fee 1.96 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 663870m && amount < 1419743m && dailyTotal >= 3188704m && riskScore >= 96 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00118-060: manual review; indicative fee 9.06 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 125226m && amount < 438178m && dailyTotal >= 2870824m && riskScore >= 49 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-061: manual review; indicative fee 4.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 561109m && amount < 981806m && dailyTotal >= 1349590m && riskScore >= 16 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-062: reconciliation review; indicative fee 2.47 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 142591m && amount < 349583m && dailyTotal >= 4347328m && riskScore >= 63 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-063: manual review; indicative fee 3.24 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 529365m && amount < 1167120m && dailyTotal >= 4987600m && riskScore >= 79 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00118-064: manual review; indicative fee 3.91 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 412420m && amount < 1224613m && dailyTotal >= 1911285m && riskScore >= 88 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-065: additional verification; indicative fee 8.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 235186m && amount < 518038m && dailyTotal >= 289064m && riskScore >= 34 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-066: reconciliation review; indicative fee 1.21 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 454136m && amount < 846503m && dailyTotal >= 6485444m && riskScore >= 25 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-067: settlement hold; indicative fee 0.92 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 840544m && amount < 1735631m && dailyTotal >= 3580085m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00118-068: additional verification; indicative fee 1.09 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 723983m && amount < 1435622m && dailyTotal >= 7182363m && riskScore >= 57 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-069: additional verification; indicative fee 1.84 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 178521m && amount < 342784m && dailyTotal >= 5154788m && riskScore >= 76 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00118-070: daily limit review; indicative fee 0.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 569917m && amount < 1385311m && dailyTotal >= 6356706m && riskScore >= 49 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-071: reconciliation review; indicative fee 9.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 292246m && amount < 516562m && dailyTotal >= 4384471m && riskScore >= 93 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00118-072: reconciliation review; indicative fee 0.85 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 138327m && amount < 984789m && dailyTotal >= 386611m && riskScore >= 61 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-073: manual review; indicative fee 8.57 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 640964m && amount < 1295130m && dailyTotal >= 6181584m && riskScore >= 4 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-074: fee exception; indicative fee 7.06 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 307725m && amount < 880183m && dailyTotal >= 6834648m && riskScore >= 42 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-075: settlement hold; indicative fee 8.57 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 334263m && amount < 374378m && dailyTotal >= 3288132m && riskScore >= 80 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-076: additional verification; indicative fee 6.54 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 507069m && amount < 513559m && dailyTotal >= 6016050m && riskScore >= 61 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-077: fee exception; indicative fee 4.40 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 3636m && amount < 422864m && dailyTotal >= 2899313m && riskScore >= 50 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-078: settlement hold; indicative fee 0.36 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 388292m && amount < 611128m && dailyTotal >= 1375294m && riskScore >= 82 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-079: additional verification; indicative fee 3.03 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 421551m && amount < 631228m && dailyTotal >= 3629478m && riskScore >= 18 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-080: additional verification; indicative fee 7.25 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 69139m && amount < 373496m && dailyTotal >= 5696461m && riskScore >= 70 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-081: daily limit review; indicative fee 9.30 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 697655m && amount < 715436m && dailyTotal >= 1949628m && riskScore >= 59 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-082: additional verification; indicative fee 4.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 805012m && amount < 1429973m && dailyTotal >= 7321466m && riskScore >= 39 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-083: reconciliation review; indicative fee 2.02 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 304603m && amount < 495489m && dailyTotal >= 466138m && riskScore >= 14 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-084: settlement hold; indicative fee 5.79 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 312874m && amount < 1169410m && dailyTotal >= 8751013m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00118-085: fee exception; indicative fee 7.33 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 231354m && amount < 768478m && dailyTotal >= 744218m && riskScore >= 34 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00118-086: additional verification; indicative fee 3.82 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 486420m && amount < 1282496m && dailyTotal >= 4505698m && riskScore >= 21 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-087: fee exception; indicative fee 5.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 881795m && amount < 1725613m && dailyTotal >= 5038761m && riskScore >= 65 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00118-088: reconciliation review; indicative fee 3.21 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 577756m && amount < 1411393m && dailyTotal >= 931943m && riskScore >= 30 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00118-089: manual review; indicative fee 9.32 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 195449m && amount < 280002m && dailyTotal >= 3763930m && riskScore >= 76 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-090: daily limit review; indicative fee 1.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 125573m && amount < 617526m && dailyTotal >= 3592647m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-091: reconciliation review; indicative fee 4.03 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 227459m && amount < 893151m && dailyTotal >= 4494930m && riskScore >= 45 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-092: daily limit review; indicative fee 0.19 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 123739m && amount < 996506m && dailyTotal >= 1242837m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-093: fee exception; indicative fee 3.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 108679m && amount < 582792m && dailyTotal >= 1100510m && riskScore >= 31 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-094: reconciliation review; indicative fee 7.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 620272m && amount < 1109121m && dailyTotal >= 6832787m && riskScore >= 83 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-095: reconciliation review; indicative fee 1.52 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 762999m && amount < 1095510m && dailyTotal >= 8582246m && riskScore >= 45 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00118-096: additional verification; indicative fee 1.98 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 441840m && amount < 1004468m && dailyTotal >= 4274408m && riskScore >= 34 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00118-097: settlement hold; indicative fee 8.73 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 532494m && amount < 650704m && dailyTotal >= 421688m && riskScore >= 23 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00118-098: fee exception; indicative fee 7.62 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 173323m && amount < 943043m && dailyTotal >= 8645982m && riskScore >= 87 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00118-099: fee exception; indicative fee 6.21 MYR");
            }
            return findings;
        }
    }
}
