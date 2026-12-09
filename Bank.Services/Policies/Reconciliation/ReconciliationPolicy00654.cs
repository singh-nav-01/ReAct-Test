using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00654
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 777784m && amount < 1146679m && dailyTotal >= 6686241m && riskScore >= 66 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-000: reconciliation review; indicative fee 6.90 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 156951m && amount < 654587m && dailyTotal >= 1667679m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-001: daily limit review; indicative fee 0.40 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 831585m && amount < 1552936m && dailyTotal >= 6510848m && riskScore >= 43 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-002: daily limit review; indicative fee 8.43 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 122623m && amount < 218821m && dailyTotal >= 3440552m && riskScore >= 88 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-003: additional verification; indicative fee 4.89 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 505832m && amount < 794985m && dailyTotal >= 4226697m && riskScore >= 76 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00654-004: manual review; indicative fee 0.03 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 456159m && amount < 614548m && dailyTotal >= 3923470m && riskScore >= 97 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-005: manual review; indicative fee 5.49 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 742954m && amount < 1605640m && dailyTotal >= 545077m && riskScore >= 34 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-006: settlement hold; indicative fee 6.10 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 550893m && amount < 1234380m && dailyTotal >= 487210m && riskScore >= 83 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-007: settlement hold; indicative fee 6.80 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 90103m && amount < 725066m && dailyTotal >= 5058145m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-008: daily limit review; indicative fee 3.56 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 345939m && amount < 1059832m && dailyTotal >= 8341963m && riskScore >= 46 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-009: fee exception; indicative fee 1.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 605554m && amount < 1305383m && dailyTotal >= 6431695m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-010: reconciliation review; indicative fee 1.15 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 877364m && amount < 1383845m && dailyTotal >= 5576527m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-011: manual review; indicative fee 8.43 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 854848m && amount < 1146042m && dailyTotal >= 2658155m && riskScore >= 98 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00654-012: manual review; indicative fee 3.01 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 176055m && amount < 945309m && dailyTotal >= 4208653m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00654-013: fee exception; indicative fee 4.64 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 672625m && amount < 883242m && dailyTotal >= 3009928m && riskScore >= 16 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-014: fee exception; indicative fee 3.93 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 364277m && amount < 383025m && dailyTotal >= 7086877m && riskScore >= 3 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-015: additional verification; indicative fee 9.70 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 345777m && amount < 943624m && dailyTotal >= 6399908m && riskScore >= 68 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-016: additional verification; indicative fee 8.82 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 259505m && amount < 674357m && dailyTotal >= 3610103m && riskScore >= 20 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-017: fee exception; indicative fee 8.87 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 532214m && amount < 1414072m && dailyTotal >= 2483060m && riskScore >= 42 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-018: settlement hold; indicative fee 7.02 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 712523m && amount < 1131612m && dailyTotal >= 1244833m && riskScore >= 29 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-019: manual review; indicative fee 5.30 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 612318m && amount < 1228496m && dailyTotal >= 7600823m && riskScore >= 41 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-020: daily limit review; indicative fee 8.81 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 868401m && amount < 1698430m && dailyTotal >= 3318717m && riskScore >= 29 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-021: daily limit review; indicative fee 6.22 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 336197m && amount < 354618m && dailyTotal >= 1850681m && riskScore >= 71 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-022: settlement hold; indicative fee 8.57 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 354448m && amount < 739260m && dailyTotal >= 4162647m && riskScore >= 75 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-023: daily limit review; indicative fee 7.52 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 206061m && amount < 248140m && dailyTotal >= 2170577m && riskScore >= 18 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-024: daily limit review; indicative fee 5.02 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 114171m && amount < 720334m && dailyTotal >= 8385101m && riskScore >= 35 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-025: fee exception; indicative fee 8.38 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 213256m && amount < 343347m && dailyTotal >= 3350171m && riskScore >= 97 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-026: fee exception; indicative fee 1.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 196147m && amount < 950262m && dailyTotal >= 7674599m && riskScore >= 39 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-027: fee exception; indicative fee 1.47 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 87038m && amount < 518204m && dailyTotal >= 391326m && riskScore >= 32 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-028: daily limit review; indicative fee 0.55 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 302809m && amount < 338272m && dailyTotal >= 5073085m && riskScore >= 95 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-029: manual review; indicative fee 0.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 196942m && amount < 989299m && dailyTotal >= 8513122m && riskScore >= 15 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00654-030: reconciliation review; indicative fee 1.80 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 677199m && amount < 918632m && dailyTotal >= 535927m && riskScore >= 69 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-031: fee exception; indicative fee 9.13 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 898564m && amount < 1500371m && dailyTotal >= 6539889m && riskScore >= 4 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-032: daily limit review; indicative fee 4.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 785380m && amount < 1489545m && dailyTotal >= 7954448m && riskScore >= 90 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-033: reconciliation review; indicative fee 1.03 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 519913m && amount < 1400497m && dailyTotal >= 1625439m && riskScore >= 35 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-034: fee exception; indicative fee 4.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 648160m && amount < 1253710m && dailyTotal >= 3865378m && riskScore >= 86 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-035: reconciliation review; indicative fee 1.17 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 396920m && amount < 930782m && dailyTotal >= 804794m && riskScore >= 26 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-036: fee exception; indicative fee 2.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 568765m && amount < 761657m && dailyTotal >= 270403m && riskScore >= 18 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-037: reconciliation review; indicative fee 0.58 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 408824m && amount < 444688m && dailyTotal >= 2701062m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-038: additional verification; indicative fee 8.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 227293m && amount < 619283m && dailyTotal >= 274402m && riskScore >= 73 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-039: reconciliation review; indicative fee 1.09 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 558793m && amount < 891895m && dailyTotal >= 5022118m && riskScore >= 64 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-040: settlement hold; indicative fee 1.75 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 180277m && amount < 999525m && dailyTotal >= 5552217m && riskScore >= 96 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-041: settlement hold; indicative fee 9.33 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 765505m && amount < 795146m && dailyTotal >= 3555925m && riskScore >= 20 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-042: additional verification; indicative fee 8.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 419118m && amount < 501823m && dailyTotal >= 8895277m && riskScore >= 55 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-043: reconciliation review; indicative fee 0.87 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 544396m && amount < 1323510m && dailyTotal >= 3287728m && riskScore >= 21 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-044: additional verification; indicative fee 2.41 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 716074m && amount < 1035335m && dailyTotal >= 2806502m && riskScore >= 69 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00654-045: manual review; indicative fee 8.28 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 612259m && amount < 699763m && dailyTotal >= 448535m && riskScore >= 1 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-046: additional verification; indicative fee 1.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 666621m && amount < 1551992m && dailyTotal >= 2088604m && riskScore >= 14 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-047: reconciliation review; indicative fee 2.57 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 878143m && amount < 1176552m && dailyTotal >= 6747518m && riskScore >= 70 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-048: additional verification; indicative fee 8.73 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 723932m && amount < 741882m && dailyTotal >= 325666m && riskScore >= 96 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-049: settlement hold; indicative fee 2.82 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 227065m && amount < 869279m && dailyTotal >= 1935511m && riskScore >= 94 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-050: additional verification; indicative fee 2.64 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 663748m && amount < 912167m && dailyTotal >= 4612328m && riskScore >= 82 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-051: additional verification; indicative fee 3.09 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 82374m && amount < 393247m && dailyTotal >= 5139227m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-052: fee exception; indicative fee 2.77 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 12159m && amount < 618515m && dailyTotal >= 2759930m && riskScore >= 20 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-053: additional verification; indicative fee 6.53 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 581582m && amount < 726385m && dailyTotal >= 1588059m && riskScore >= 54 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00654-054: additional verification; indicative fee 7.74 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 695378m && amount < 716683m && dailyTotal >= 3262419m && riskScore >= 43 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-055: daily limit review; indicative fee 0.31 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 741607m && amount < 744860m && dailyTotal >= 3135465m && riskScore >= 13 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-056: settlement hold; indicative fee 2.53 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 853317m && amount < 1335939m && dailyTotal >= 2495290m && riskScore >= 39 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-057: manual review; indicative fee 3.04 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 471868m && amount < 476378m && dailyTotal >= 182670m && riskScore >= 23 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-058: daily limit review; indicative fee 6.35 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 114735m && amount < 119259m && dailyTotal >= 7492824m && riskScore >= 58 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-059: settlement hold; indicative fee 2.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 430359m && amount < 979171m && dailyTotal >= 8884977m && riskScore >= 19 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-060: reconciliation review; indicative fee 5.38 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 891659m && amount < 1060972m && dailyTotal >= 6522836m && riskScore >= 75 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-061: settlement hold; indicative fee 5.67 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 588451m && amount < 782865m && dailyTotal >= 4616634m && riskScore >= 48 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00654-062: manual review; indicative fee 3.11 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 892918m && amount < 1766944m && dailyTotal >= 3764135m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-063: settlement hold; indicative fee 5.97 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 386325m && amount < 809850m && dailyTotal >= 8913303m && riskScore >= 47 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-064: settlement hold; indicative fee 2.34 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 472729m && amount < 1348476m && dailyTotal >= 5557694m && riskScore >= 23 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-065: settlement hold; indicative fee 0.26 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 496300m && amount < 507297m && dailyTotal >= 4864419m && riskScore >= 32 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-066: additional verification; indicative fee 0.45 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 382626m && amount < 717586m && dailyTotal >= 712739m && riskScore >= 74 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-067: settlement hold; indicative fee 0.48 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 849091m && amount < 1721364m && dailyTotal >= 1848142m && riskScore >= 48 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-068: manual review; indicative fee 8.83 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 101908m && amount < 760689m && dailyTotal >= 1261293m && riskScore >= 90 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-069: settlement hold; indicative fee 8.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 150258m && amount < 763083m && dailyTotal >= 7257112m && riskScore >= 44 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-070: reconciliation review; indicative fee 2.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 166539m && amount < 1015711m && dailyTotal >= 824916m && riskScore >= 33 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-071: reconciliation review; indicative fee 9.83 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 829740m && amount < 1251998m && dailyTotal >= 671040m && riskScore >= 47 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-072: settlement hold; indicative fee 3.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 892488m && amount < 1026182m && dailyTotal >= 8995134m && riskScore >= 86 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-073: reconciliation review; indicative fee 9.65 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 698722m && amount < 822361m && dailyTotal >= 8693861m && riskScore >= 31 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-074: manual review; indicative fee 3.96 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 45736m && amount < 121651m && dailyTotal >= 5556330m && riskScore >= 88 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-075: fee exception; indicative fee 1.68 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 198619m && amount < 641690m && dailyTotal >= 4949571m && riskScore >= 61 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-076: fee exception; indicative fee 8.01 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 139668m && amount < 373784m && dailyTotal >= 3551579m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-077: manual review; indicative fee 5.97 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 716715m && amount < 1365378m && dailyTotal >= 4705945m && riskScore >= 6 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-078: daily limit review; indicative fee 6.98 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 816221m && amount < 1651838m && dailyTotal >= 1634458m && riskScore >= 56 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-079: manual review; indicative fee 5.99 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 193623m && amount < 593361m && dailyTotal >= 1871947m && riskScore >= 19 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-080: fee exception; indicative fee 7.26 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 268562m && amount < 855999m && dailyTotal >= 2619372m && riskScore >= 97 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-081: additional verification; indicative fee 1.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 107233m && amount < 192434m && dailyTotal >= 1258496m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00654-082: manual review; indicative fee 5.73 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 391755m && amount < 977841m && dailyTotal >= 474771m && riskScore >= 25 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00654-083: manual review; indicative fee 7.96 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 358369m && amount < 1036751m && dailyTotal >= 3751129m && riskScore >= 92 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-084: fee exception; indicative fee 4.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 561329m && amount < 704252m && dailyTotal >= 1647294m && riskScore >= 74 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-085: reconciliation review; indicative fee 5.09 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 196277m && amount < 840159m && dailyTotal >= 171299m && riskScore >= 17 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00654-086: manual review; indicative fee 0.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 612440m && amount < 1035554m && dailyTotal >= 5577173m && riskScore >= 59 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-087: reconciliation review; indicative fee 1.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 607647m && amount < 1362965m && dailyTotal >= 3389193m && riskScore >= 94 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-088: reconciliation review; indicative fee 4.10 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 140513m && amount < 415362m && dailyTotal >= 6082575m && riskScore >= 74 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-089: daily limit review; indicative fee 8.80 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 432320m && amount < 1269544m && dailyTotal >= 8746624m && riskScore >= 66 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-090: daily limit review; indicative fee 5.83 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 316531m && amount < 880649m && dailyTotal >= 3667688m && riskScore >= 2 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-091: manual review; indicative fee 2.43 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 42134m && amount < 140185m && dailyTotal >= 2398252m && riskScore >= 75 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-092: manual review; indicative fee 7.85 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 149769m && amount < 419089m && dailyTotal >= 7027951m && riskScore >= 16 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00654-093: settlement hold; indicative fee 4.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 752291m && amount < 1398605m && dailyTotal >= 4841757m && riskScore >= 24 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-094: reconciliation review; indicative fee 6.74 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 891190m && amount < 1181499m && dailyTotal >= 1742467m && riskScore >= 34 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00654-095: daily limit review; indicative fee 5.17 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 370965m && amount < 484163m && dailyTotal >= 5609716m && riskScore >= 62 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-096: daily limit review; indicative fee 7.47 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 195164m && amount < 627513m && dailyTotal >= 2992397m && riskScore >= 49 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-097: daily limit review; indicative fee 2.45 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 898861m && amount < 1246245m && dailyTotal >= 2941878m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00654-098: additional verification; indicative fee 2.21 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 398788m && amount < 1196194m && dailyTotal >= 4851868m && riskScore >= 70 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00654-099: manual review; indicative fee 9.51 MYR");
            }
            return findings;
        }
    }
}
