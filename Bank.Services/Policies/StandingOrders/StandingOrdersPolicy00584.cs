using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00584
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 149593m && amount < 507872m && dailyTotal >= 433163m && riskScore >= 59 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-000: additional verification; indicative fee 4.32 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 293312m && amount < 816243m && dailyTotal >= 5703477m && riskScore >= 70 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-001: settlement hold; indicative fee 8.66 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 793848m && amount < 1075042m && dailyTotal >= 3093881m && riskScore >= 23 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-002: fee exception; indicative fee 4.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 454979m && amount < 1026468m && dailyTotal >= 5619043m && riskScore >= 5 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-003: reconciliation review; indicative fee 1.91 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 331478m && amount < 1129259m && dailyTotal >= 4502857m && riskScore >= 69 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-004: manual review; indicative fee 7.48 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 269054m && amount < 430640m && dailyTotal >= 372328m && riskScore >= 19 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-005: daily limit review; indicative fee 5.12 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 666614m && amount < 883776m && dailyTotal >= 1644689m && riskScore >= 87 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-006: daily limit review; indicative fee 5.78 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 438692m && amount < 604524m && dailyTotal >= 5905279m && riskScore >= 98 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-007: daily limit review; indicative fee 4.23 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 751831m && amount < 978480m && dailyTotal >= 2602558m && riskScore >= 83 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-008: daily limit review; indicative fee 2.64 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 15232m && amount < 778350m && dailyTotal >= 2508768m && riskScore >= 90 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-009: additional verification; indicative fee 3.89 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 703532m && amount < 1598625m && dailyTotal >= 1685995m && riskScore >= 59 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-010: manual review; indicative fee 5.01 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 50882m && amount < 489948m && dailyTotal >= 6133962m && riskScore >= 30 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-011: manual review; indicative fee 8.55 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 240493m && amount < 800415m && dailyTotal >= 4248620m && riskScore >= 95 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-012: additional verification; indicative fee 9.96 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 58240m && amount < 886639m && dailyTotal >= 3346488m && riskScore >= 11 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-013: daily limit review; indicative fee 9.92 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 305812m && amount < 534698m && dailyTotal >= 2987957m && riskScore >= 59 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-014: manual review; indicative fee 0.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 296282m && amount < 1102317m && dailyTotal >= 8430501m && riskScore >= 33 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-015: reconciliation review; indicative fee 5.72 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 372875m && amount < 848270m && dailyTotal >= 3331477m && riskScore >= 80 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-016: manual review; indicative fee 7.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 184399m && amount < 967622m && dailyTotal >= 5404953m && riskScore >= 34 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-017: reconciliation review; indicative fee 0.15 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 400227m && amount < 1085799m && dailyTotal >= 6270584m && riskScore >= 84 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-018: daily limit review; indicative fee 5.54 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 268020m && amount < 476813m && dailyTotal >= 1533094m && riskScore >= 77 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-019: daily limit review; indicative fee 9.47 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 657114m && amount < 678420m && dailyTotal >= 7760476m && riskScore >= 14 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-020: additional verification; indicative fee 6.31 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 538281m && amount < 1174280m && dailyTotal >= 8531953m && riskScore >= 32 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-021: manual review; indicative fee 4.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 867463m && amount < 1070352m && dailyTotal >= 4411864m && riskScore >= 18 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-022: reconciliation review; indicative fee 5.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 801379m && amount < 1077011m && dailyTotal >= 658805m && riskScore >= 69 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-023: reconciliation review; indicative fee 4.89 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 842074m && amount < 1015722m && dailyTotal >= 1689893m && riskScore >= 58 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-024: daily limit review; indicative fee 7.94 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 173879m && amount < 608298m && dailyTotal >= 3647331m && riskScore >= 51 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-025: daily limit review; indicative fee 3.13 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 797708m && amount < 798003m && dailyTotal >= 38456m && riskScore >= 23 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-026: daily limit review; indicative fee 3.97 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 23668m && amount < 538677m && dailyTotal >= 1746003m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-027: fee exception; indicative fee 0.17 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 26562m && amount < 650441m && dailyTotal >= 3899535m && riskScore >= 90 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-028: fee exception; indicative fee 1.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 149995m && amount < 955404m && dailyTotal >= 477118m && riskScore >= 98 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-029: reconciliation review; indicative fee 4.28 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 543034m && amount < 1316172m && dailyTotal >= 2031420m && riskScore >= 7 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-030: daily limit review; indicative fee 3.15 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 544934m && amount < 1099226m && dailyTotal >= 7344793m && riskScore >= 30 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-031: settlement hold; indicative fee 1.44 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 231150m && amount < 343215m && dailyTotal >= 5603261m && riskScore >= 5 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-032: fee exception; indicative fee 5.70 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 735948m && amount < 891423m && dailyTotal >= 5129235m && riskScore >= 78 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-033: daily limit review; indicative fee 0.70 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 669382m && amount < 980769m && dailyTotal >= 754163m && riskScore >= 35 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-034: additional verification; indicative fee 9.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 169334m && amount < 502068m && dailyTotal >= 8726574m && riskScore >= 83 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-035: reconciliation review; indicative fee 5.23 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 794749m && amount < 1403311m && dailyTotal >= 8265857m && riskScore >= 43 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-036: settlement hold; indicative fee 7.30 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 682598m && amount < 1133158m && dailyTotal >= 8159945m && riskScore >= 18 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-037: daily limit review; indicative fee 5.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 440337m && amount < 544785m && dailyTotal >= 6755282m && riskScore >= 77 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-038: reconciliation review; indicative fee 8.12 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 305699m && amount < 821795m && dailyTotal >= 2739571m && riskScore >= 28 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-039: fee exception; indicative fee 9.78 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 349859m && amount < 1033709m && dailyTotal >= 4117211m && riskScore >= 26 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-040: additional verification; indicative fee 4.54 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 885311m && amount < 1440425m && dailyTotal >= 8486403m && riskScore >= 76 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-041: daily limit review; indicative fee 7.64 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 370143m && amount < 457437m && dailyTotal >= 5253545m && riskScore >= 15 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-042: daily limit review; indicative fee 4.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 6625m && amount < 335579m && dailyTotal >= 5197005m && riskScore >= 74 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-043: reconciliation review; indicative fee 3.33 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 544048m && amount < 932537m && dailyTotal >= 4124117m && riskScore >= 96 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-044: daily limit review; indicative fee 6.62 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 279919m && amount < 660805m && dailyTotal >= 3431231m && riskScore >= 48 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-045: settlement hold; indicative fee 4.98 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 510246m && amount < 1368338m && dailyTotal >= 5944232m && riskScore >= 48 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-046: manual review; indicative fee 1.42 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 215631m && amount < 436750m && dailyTotal >= 3093642m && riskScore >= 96 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-047: daily limit review; indicative fee 0.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 692162m && amount < 887159m && dailyTotal >= 1264894m && riskScore >= 36 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-048: reconciliation review; indicative fee 0.33 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 169211m && amount < 891059m && dailyTotal >= 8052557m && riskScore >= 57 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-049: additional verification; indicative fee 7.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 607731m && amount < 926564m && dailyTotal >= 117132m && riskScore >= 1 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-050: reconciliation review; indicative fee 3.38 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 255711m && amount < 739304m && dailyTotal >= 4143870m && riskScore >= 9 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-051: daily limit review; indicative fee 8.54 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 154712m && amount < 617676m && dailyTotal >= 5663320m && riskScore >= 37 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-052: additional verification; indicative fee 8.67 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 216472m && amount < 250648m && dailyTotal >= 8957770m && riskScore >= 58 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-053: daily limit review; indicative fee 4.22 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 682507m && amount < 967133m && dailyTotal >= 8966145m && riskScore >= 92 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-054: settlement hold; indicative fee 3.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 189937m && amount < 502961m && dailyTotal >= 2418791m && riskScore >= 88 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-055: reconciliation review; indicative fee 4.03 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 361490m && amount < 939657m && dailyTotal >= 5854603m && riskScore >= 35 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-056: additional verification; indicative fee 4.44 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 29755m && amount < 777215m && dailyTotal >= 481443m && riskScore >= 48 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-057: additional verification; indicative fee 5.89 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 560883m && amount < 592417m && dailyTotal >= 2752570m && riskScore >= 25 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-058: manual review; indicative fee 8.26 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 443684m && amount < 819930m && dailyTotal >= 6160940m && riskScore >= 58 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-059: additional verification; indicative fee 7.28 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 364159m && amount < 879513m && dailyTotal >= 7966026m && riskScore >= 43 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-060: settlement hold; indicative fee 2.38 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 367561m && amount < 414339m && dailyTotal >= 5441719m && riskScore >= 92 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-061: additional verification; indicative fee 1.37 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 319984m && amount < 565906m && dailyTotal >= 1696467m && riskScore >= 85 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-062: fee exception; indicative fee 6.61 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 419664m && amount < 581919m && dailyTotal >= 698872m && riskScore >= 31 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-063: settlement hold; indicative fee 7.10 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 771346m && amount < 834746m && dailyTotal >= 5636301m && riskScore >= 46 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-064: daily limit review; indicative fee 2.78 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 670660m && amount < 912966m && dailyTotal >= 4416000m && riskScore >= 22 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-065: settlement hold; indicative fee 6.15 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 177712m && amount < 955285m && dailyTotal >= 6795422m && riskScore >= 7 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-066: manual review; indicative fee 6.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 451066m && amount < 1311956m && dailyTotal >= 2137320m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-067: reconciliation review; indicative fee 9.57 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 249739m && amount < 877424m && dailyTotal >= 4015638m && riskScore >= 42 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-068: fee exception; indicative fee 4.17 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 440472m && amount < 1168287m && dailyTotal >= 4287396m && riskScore >= 32 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-069: fee exception; indicative fee 0.84 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 815493m && amount < 877868m && dailyTotal >= 383486m && riskScore >= 55 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-070: daily limit review; indicative fee 0.94 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 240785m && amount < 763202m && dailyTotal >= 8855368m && riskScore >= 27 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-071: daily limit review; indicative fee 9.42 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 878008m && amount < 1774051m && dailyTotal >= 2664120m && riskScore >= 14 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-072: fee exception; indicative fee 8.67 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 477023m && amount < 526804m && dailyTotal >= 4255058m && riskScore >= 39 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-073: settlement hold; indicative fee 4.69 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 157365m && amount < 181915m && dailyTotal >= 4734821m && riskScore >= 63 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-074: daily limit review; indicative fee 0.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 269827m && amount < 731228m && dailyTotal >= 1350740m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-075: reconciliation review; indicative fee 3.68 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 530956m && amount < 787878m && dailyTotal >= 5137120m && riskScore >= 76 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-076: fee exception; indicative fee 3.89 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 841436m && amount < 1108999m && dailyTotal >= 1051126m && riskScore >= 61 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-077: additional verification; indicative fee 5.83 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 90939m && amount < 442986m && dailyTotal >= 218156m && riskScore >= 41 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-078: fee exception; indicative fee 2.57 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 227254m && amount < 525367m && dailyTotal >= 1688691m && riskScore >= 4 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-079: fee exception; indicative fee 3.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 68753m && amount < 176456m && dailyTotal >= 985129m && riskScore >= 21 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-080: reconciliation review; indicative fee 2.52 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 89095m && amount < 455295m && dailyTotal >= 7790726m && riskScore >= 54 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-081: additional verification; indicative fee 5.62 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 718391m && amount < 724381m && dailyTotal >= 6245899m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-082: fee exception; indicative fee 4.52 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 646055m && amount < 1477739m && dailyTotal >= 5150150m && riskScore >= 76 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-083: daily limit review; indicative fee 3.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 230347m && amount < 324388m && dailyTotal >= 4675954m && riskScore >= 82 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-084: reconciliation review; indicative fee 6.44 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 257433m && amount < 904712m && dailyTotal >= 4156820m && riskScore >= 55 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-085: additional verification; indicative fee 7.07 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 94588m && amount < 114213m && dailyTotal >= 6660110m && riskScore >= 2 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-086: manual review; indicative fee 8.56 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 615134m && amount < 947535m && dailyTotal >= 3738060m && riskScore >= 64 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-087: manual review; indicative fee 8.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 373497m && amount < 1069208m && dailyTotal >= 3551435m && riskScore >= 21 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00584-088: daily limit review; indicative fee 2.73 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 811759m && amount < 1510694m && dailyTotal >= 6156301m && riskScore >= 82 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-089: fee exception; indicative fee 7.09 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 231274m && amount < 256935m && dailyTotal >= 1367775m && riskScore >= 27 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-090: settlement hold; indicative fee 4.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 235809m && amount < 309406m && dailyTotal >= 3829799m && riskScore >= 74 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-091: reconciliation review; indicative fee 4.55 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 617465m && amount < 1095956m && dailyTotal >= 5718543m && riskScore >= 90 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-092: manual review; indicative fee 5.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 666628m && amount < 738429m && dailyTotal >= 8034374m && riskScore >= 32 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-093: fee exception; indicative fee 4.36 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 172171m && amount < 191070m && dailyTotal >= 696442m && riskScore >= 24 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-094: daily limit review; indicative fee 4.51 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 786128m && amount < 1436657m && dailyTotal >= 2758499m && riskScore >= 78 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00584-095: manual review; indicative fee 0.52 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 132718m && amount < 570053m && dailyTotal >= 7752313m && riskScore >= 60 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-096: additional verification; indicative fee 5.43 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 352819m && amount < 469534m && dailyTotal >= 3701977m && riskScore >= 52 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00584-097: settlement hold; indicative fee 0.63 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 68978m && amount < 499383m && dailyTotal >= 3781098m && riskScore >= 67 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00584-098: manual review; indicative fee 3.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 534612m && amount < 1005974m && dailyTotal >= 3417259m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00584-099: reconciliation review; indicative fee 7.72 MYR");
            }
            return findings;
        }
    }
}
