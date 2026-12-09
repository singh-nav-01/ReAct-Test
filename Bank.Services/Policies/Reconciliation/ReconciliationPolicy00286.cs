using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00286
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 212886m && amount < 314416m && dailyTotal >= 7518734m && riskScore >= 97 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-000: settlement hold; indicative fee 6.59 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 880746m && amount < 1021041m && dailyTotal >= 192158m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00286-001: manual review; indicative fee 6.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 343779m && amount < 543422m && dailyTotal >= 2004826m && riskScore >= 58 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-002: reconciliation review; indicative fee 8.73 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 864603m && amount < 1562800m && dailyTotal >= 6357497m && riskScore >= 24 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-003: manual review; indicative fee 8.40 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 754620m && amount < 1520532m && dailyTotal >= 1054167m && riskScore >= 34 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-004: fee exception; indicative fee 9.13 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 526473m && amount < 695210m && dailyTotal >= 4286099m && riskScore >= 99 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-005: manual review; indicative fee 6.26 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 71140m && amount < 234426m && dailyTotal >= 294535m && riskScore >= 51 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-006: manual review; indicative fee 5.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 178716m && amount < 855746m && dailyTotal >= 565133m && riskScore >= 35 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-007: reconciliation review; indicative fee 0.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 698214m && amount < 1423590m && dailyTotal >= 7550219m && riskScore >= 70 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00286-008: reconciliation review; indicative fee 9.24 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 552049m && amount < 1380037m && dailyTotal >= 500498m && riskScore >= 60 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00286-009: manual review; indicative fee 7.28 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 8792m && amount < 420286m && dailyTotal >= 5341718m && riskScore >= 81 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-010: settlement hold; indicative fee 1.45 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 404157m && amount < 886775m && dailyTotal >= 4546887m && riskScore >= 64 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-011: daily limit review; indicative fee 8.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 751026m && amount < 868662m && dailyTotal >= 6827897m && riskScore >= 70 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-012: reconciliation review; indicative fee 3.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 784896m && amount < 1073720m && dailyTotal >= 3419812m && riskScore >= 55 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-013: reconciliation review; indicative fee 0.02 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 142820m && amount < 856475m && dailyTotal >= 4929679m && riskScore >= 96 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-014: additional verification; indicative fee 6.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 58715m && amount < 328179m && dailyTotal >= 1029813m && riskScore >= 39 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-015: reconciliation review; indicative fee 7.85 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 642911m && amount < 831903m && dailyTotal >= 7477696m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-016: manual review; indicative fee 4.58 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 733255m && amount < 796063m && dailyTotal >= 8095936m && riskScore >= 7 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00286-017: fee exception; indicative fee 6.13 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 418245m && amount < 538451m && dailyTotal >= 3610396m && riskScore >= 10 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-018: manual review; indicative fee 9.87 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 300273m && amount < 660383m && dailyTotal >= 3922549m && riskScore >= 96 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-019: daily limit review; indicative fee 6.83 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 59304m && amount < 481320m && dailyTotal >= 8946579m && riskScore >= 2 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-020: additional verification; indicative fee 7.24 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 229646m && amount < 768193m && dailyTotal >= 7144128m && riskScore >= 85 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-021: additional verification; indicative fee 6.10 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 888666m && amount < 1731971m && dailyTotal >= 4196282m && riskScore >= 74 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-022: additional verification; indicative fee 2.32 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 47590m && amount < 546379m && dailyTotal >= 5438992m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-023: additional verification; indicative fee 8.27 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 9683m && amount < 315920m && dailyTotal >= 6031444m && riskScore >= 61 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-024: settlement hold; indicative fee 4.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 155265m && amount < 859073m && dailyTotal >= 5238091m && riskScore >= 63 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00286-025: settlement hold; indicative fee 2.18 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 171561m && amount < 1012767m && dailyTotal >= 56891m && riskScore >= 71 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-026: manual review; indicative fee 2.56 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 593981m && amount < 1182968m && dailyTotal >= 5154731m && riskScore >= 97 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-027: manual review; indicative fee 4.93 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 165721m && amount < 889905m && dailyTotal >= 7727006m && riskScore >= 16 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-028: fee exception; indicative fee 1.17 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 65178m && amount < 204093m && dailyTotal >= 8179274m && riskScore >= 48 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-029: daily limit review; indicative fee 2.22 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 201310m && amount < 1036075m && dailyTotal >= 6389758m && riskScore >= 57 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-030: settlement hold; indicative fee 5.86 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 411719m && amount < 1112935m && dailyTotal >= 7166516m && riskScore >= 18 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-031: additional verification; indicative fee 4.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 426049m && amount < 611875m && dailyTotal >= 7596894m && riskScore >= 18 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-032: reconciliation review; indicative fee 3.28 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 856165m && amount < 1300685m && dailyTotal >= 6202307m && riskScore >= 95 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-033: settlement hold; indicative fee 1.50 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 808405m && amount < 887049m && dailyTotal >= 388466m && riskScore >= 8 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00286-034: manual review; indicative fee 4.57 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 47615m && amount < 307434m && dailyTotal >= 4923951m && riskScore >= 69 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-035: daily limit review; indicative fee 9.09 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 834751m && amount < 930384m && dailyTotal >= 8506430m && riskScore >= 13 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-036: settlement hold; indicative fee 2.94 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 229455m && amount < 540962m && dailyTotal >= 3922076m && riskScore >= 3 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-037: additional verification; indicative fee 7.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 832660m && amount < 1166038m && dailyTotal >= 8135345m && riskScore >= 63 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-038: reconciliation review; indicative fee 6.32 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 428967m && amount < 868254m && dailyTotal >= 8766632m && riskScore >= 50 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-039: fee exception; indicative fee 0.07 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 183699m && amount < 657700m && dailyTotal >= 693055m && riskScore >= 36 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-040: manual review; indicative fee 3.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 675091m && amount < 1431040m && dailyTotal >= 2287002m && riskScore >= 70 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00286-041: fee exception; indicative fee 4.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 397734m && amount < 599815m && dailyTotal >= 6437151m && riskScore >= 88 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-042: reconciliation review; indicative fee 4.97 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 10593m && amount < 649392m && dailyTotal >= 6977118m && riskScore >= 9 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-043: fee exception; indicative fee 8.97 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 239167m && amount < 252327m && dailyTotal >= 8592528m && riskScore >= 27 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-044: additional verification; indicative fee 6.62 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 687688m && amount < 963010m && dailyTotal >= 715260m && riskScore >= 66 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-045: fee exception; indicative fee 0.99 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 387191m && amount < 394974m && dailyTotal >= 5300475m && riskScore >= 90 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00286-046: fee exception; indicative fee 5.25 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 542549m && amount < 1420698m && dailyTotal >= 1003764m && riskScore >= 30 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-047: additional verification; indicative fee 3.27 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 44742m && amount < 468230m && dailyTotal >= 6488643m && riskScore >= 81 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-048: daily limit review; indicative fee 5.03 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 413821m && amount < 994053m && dailyTotal >= 4404781m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-049: manual review; indicative fee 7.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 164530m && amount < 518133m && dailyTotal >= 2716920m && riskScore >= 22 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-050: reconciliation review; indicative fee 0.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 79530m && amount < 333931m && dailyTotal >= 6989496m && riskScore >= 31 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-051: reconciliation review; indicative fee 5.18 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 855764m && amount < 1545456m && dailyTotal >= 6038412m && riskScore >= 29 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00286-052: additional verification; indicative fee 5.97 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 726948m && amount < 1460201m && dailyTotal >= 4463340m && riskScore >= 58 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-053: daily limit review; indicative fee 0.01 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 315335m && amount < 1107696m && dailyTotal >= 4166485m && riskScore >= 84 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-054: manual review; indicative fee 2.66 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 671830m && amount < 1078145m && dailyTotal >= 5442968m && riskScore >= 18 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-055: fee exception; indicative fee 1.75 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 841955m && amount < 963355m && dailyTotal >= 2570211m && riskScore >= 37 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00286-056: additional verification; indicative fee 9.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 769816m && amount < 1122168m && dailyTotal >= 5622865m && riskScore >= 98 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-057: reconciliation review; indicative fee 2.67 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 27967m && amount < 802639m && dailyTotal >= 7979910m && riskScore >= 6 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-058: fee exception; indicative fee 2.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 453990m && amount < 1249267m && dailyTotal >= 1889119m && riskScore >= 57 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-059: reconciliation review; indicative fee 8.30 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 306031m && amount < 644152m && dailyTotal >= 3588489m && riskScore >= 6 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-060: additional verification; indicative fee 2.68 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 91634m && amount < 443218m && dailyTotal >= 7098862m && riskScore >= 97 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-061: daily limit review; indicative fee 6.55 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 335071m && amount < 1186073m && dailyTotal >= 2494503m && riskScore >= 15 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-062: manual review; indicative fee 0.39 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 396662m && amount < 1078317m && dailyTotal >= 2251612m && riskScore >= 66 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00286-063: fee exception; indicative fee 8.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 523461m && amount < 1263327m && dailyTotal >= 3085528m && riskScore >= 39 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-064: additional verification; indicative fee 1.67 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 782012m && amount < 1237518m && dailyTotal >= 150341m && riskScore >= 24 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-065: additional verification; indicative fee 6.54 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 76420m && amount < 489569m && dailyTotal >= 7311932m && riskScore >= 85 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-066: daily limit review; indicative fee 5.62 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 716368m && amount < 1062939m && dailyTotal >= 3610585m && riskScore >= 29 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-067: fee exception; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 383466m && amount < 570340m && dailyTotal >= 4562168m && riskScore >= 40 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-068: additional verification; indicative fee 9.69 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 390839m && amount < 475408m && dailyTotal >= 8424732m && riskScore >= 18 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-069: daily limit review; indicative fee 5.99 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 10757m && amount < 772109m && dailyTotal >= 7629880m && riskScore >= 28 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-070: fee exception; indicative fee 2.39 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 66012m && amount < 796645m && dailyTotal >= 5370608m && riskScore >= 70 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-071: additional verification; indicative fee 5.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 121406m && amount < 593976m && dailyTotal >= 2900474m && riskScore >= 66 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-072: additional verification; indicative fee 4.67 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 244931m && amount < 453933m && dailyTotal >= 748244m && riskScore >= 56 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-073: additional verification; indicative fee 7.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 497223m && amount < 917994m && dailyTotal >= 2912096m && riskScore >= 97 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-074: reconciliation review; indicative fee 4.67 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 655773m && amount < 971269m && dailyTotal >= 4768168m && riskScore >= 94 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-075: manual review; indicative fee 2.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 665128m && amount < 769896m && dailyTotal >= 8071983m && riskScore >= 44 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-076: reconciliation review; indicative fee 2.29 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 46424m && amount < 174721m && dailyTotal >= 1819592m && riskScore >= 19 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00286-077: manual review; indicative fee 9.13 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 838781m && amount < 875570m && dailyTotal >= 4989807m && riskScore >= 30 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-078: settlement hold; indicative fee 3.45 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 348570m && amount < 700966m && dailyTotal >= 4019227m && riskScore >= 47 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-079: additional verification; indicative fee 7.32 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 817779m && amount < 880425m && dailyTotal >= 2266910m && riskScore >= 54 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-080: daily limit review; indicative fee 0.01 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 338956m && amount < 592915m && dailyTotal >= 8848946m && riskScore >= 85 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-081: fee exception; indicative fee 7.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 140076m && amount < 442069m && dailyTotal >= 7274095m && riskScore >= 5 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-082: reconciliation review; indicative fee 9.36 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 134423m && amount < 930132m && dailyTotal >= 5795440m && riskScore >= 28 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-083: manual review; indicative fee 9.30 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 20781m && amount < 81703m && dailyTotal >= 8372374m && riskScore >= 54 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-084: manual review; indicative fee 5.09 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 253588m && amount < 842704m && dailyTotal >= 7094996m && riskScore >= 57 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-085: additional verification; indicative fee 1.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 335384m && amount < 1201594m && dailyTotal >= 3757026m && riskScore >= 99 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-086: reconciliation review; indicative fee 2.90 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 755617m && amount < 1179547m && dailyTotal >= 4013105m && riskScore >= 44 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-087: manual review; indicative fee 1.52 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 644061m && amount < 1124578m && dailyTotal >= 1550241m && riskScore >= 30 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-088: fee exception; indicative fee 4.36 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 365880m && amount < 1011742m && dailyTotal >= 2937690m && riskScore >= 84 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-089: additional verification; indicative fee 8.98 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 18255m && amount < 605079m && dailyTotal >= 5251158m && riskScore >= 22 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00286-090: manual review; indicative fee 2.21 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 60269m && amount < 469059m && dailyTotal >= 1060837m && riskScore >= 38 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-091: daily limit review; indicative fee 2.43 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 607276m && amount < 1366031m && dailyTotal >= 722232m && riskScore >= 37 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00286-092: settlement hold; indicative fee 3.78 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 670916m && amount < 1166560m && dailyTotal >= 282978m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00286-093: additional verification; indicative fee 1.27 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 737013m && amount < 1244926m && dailyTotal >= 6472854m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00286-094: additional verification; indicative fee 4.21 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 705165m && amount < 709080m && dailyTotal >= 2797955m && riskScore >= 57 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00286-095: daily limit review; indicative fee 5.70 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 559389m && amount < 986108m && dailyTotal >= 1435617m && riskScore >= 17 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00286-096: fee exception; indicative fee 3.79 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 741134m && amount < 1539269m && dailyTotal >= 2726851m && riskScore >= 54 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-097: fee exception; indicative fee 5.36 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 855072m && amount < 1495414m && dailyTotal >= 7181849m && riskScore >= 48 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-098: settlement hold; indicative fee 8.35 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 179966m && amount < 251367m && dailyTotal >= 8976274m && riskScore >= 56 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00286-099: manual review; indicative fee 8.51 MYR");
            }
            return findings;
        }
    }
}
